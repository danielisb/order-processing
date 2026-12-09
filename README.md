# Order Processing and Approval System

A small ASP.NET Core API and Node-RED workflow for a fictional order processing scenario. The API owns order data and pricing; Node-RED owns approval decisions.

## Prerequisites

- .NET 8 SDK (check `dotnet --list-sdks`)
- Node.js 22 and npm

## Run locally

From the project folder, start the API in terminal 1:

```sh
dotnet run --project src/OrderProcessing.Api/OrderProcessing.Api.csproj -- --urls http://127.0.0.1:5080
```

In terminal 2 install Node-RED 4.x and start it (installation is needed only once):

```sh
npm install -g node-red@4
```

From the project folder in terminal 2, start Node-RED with a temporary copy of the exported flow:

```sh
node_red_dir="$(mktemp -d)"
cp node-red/flows.json "$node_red_dir/flows.json"
node-red --userDir "$node_red_dir" --port 1880
```

Open <http://127.0.0.1:1880> to inspect the loaded `Order Approval` flow. It uses built-in nodes.

Open Swagger at <http://127.0.0.1:5080/swagger>. Keep both terminals running. The API calls Node-RED on port 1880, and Node-RED retrieves order details from the API on port 5080. Data is stored in memory and resets when the API restarts.

## API endpoints

| Method | Path | Purpose |
| --- | --- | --- |
| POST | `/api/orders` | Create a pending order; returns 201 and its details |
| GET | `/api/orders/{id}` | Return customer, items, status and calculated amount |
| POST | `/api/orders/{id}/process` | Send the ID to Node-RED and persist its decision |
| POST | `/evaluate-order` (port 1880) | Node-RED endpoint; fetches order details and returns a decision |

Provide either `customer` (new customer) or `customerId` (existing customer), not both. Prices and quantities must be positive. The customer name and product names are required.

## Sample request and response

```sh
curl -X POST http://127.0.0.1:5080/api/orders \
  -H 'Content-Type: application/json' \
  -d '{"customer":{"name":"Alex Morgan","customerType":"Preferred"},"items":[{"productName":"Office Chair","quantity":2,"unitPrice":3000}]}'
```

On a fresh API instance the response is HTTP 201 (timestamp is illustrative):

```json
{
  "id": 1,
  "customerId": 1,
  "customerName": "Alex Morgan",
  "customerType": "Preferred",
  "status": "Pending",
  "createdAt": "2026-01-01T12:00:00+00:00",
  "items": [{"id":1,"orderId":1,"productName":"Office Chair","quantity":2,"unitPrice":3000,"subtotal":6000}],
  "amount": 5400
}
```

Use the actual ID from the creation response:

```sh
curl -X POST http://127.0.0.1:5080/api/orders/1/process
curl http://127.0.0.1:5080/api/orders/1
```

The process response is HTTP 200:

```json
{"orderId":1,"status":"RequiresApproval","reason":"Amount exceeds 5000"}
```

The subsequent GET returns the updated status. The Node-RED response has the same ID and reason but uses the field `decision` rather than `status`.

## Pricing and approval

The API totals the order items using `RegularPricing` or `PreferredCustomerPricing`. Preferred customers receive a fictional 10% discount. Both strategies round the final amount to two decimal places.

Node-RED fetches the order via GET and applies these rules:

| Order data and amount | Decision |
| --- | --- |
| Invalid data or amount ≤ 0 | `Rejected` |
| Valid data and amount > 5,000 | `RequiresApproval` |
| Valid data and amount > 0 and ≤ 5,000 | `Approved` |

The API returns HTTP 400 for invalid requests and HTTP 404 for missing resources. If processing fails, the API returns HTTP 502 and preserves the order status.
