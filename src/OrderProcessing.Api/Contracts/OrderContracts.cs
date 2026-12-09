using OrderProcessing.Api.Domain;

namespace OrderProcessing.Api.Contracts;

public sealed record CreateCustomerRequest(string? Name, CustomerType? CustomerType);
public sealed record CreateOrderItemRequest(string? ProductName, int Quantity, decimal UnitPrice);
public sealed record CreateOrderRequest(int? CustomerId, CreateCustomerRequest? Customer, List<CreateOrderItemRequest?>? Items);
public sealed record OrderResponse(int Id, int CustomerId, string CustomerName, CustomerType CustomerType,
    OrderStatus Status, DateTimeOffset CreatedAt, IReadOnlyList<OrderItem> Items, decimal Amount);
public sealed record ApprovalResponse(int OrderId, string? Decision, string? Reason);
public sealed record ProcessOrderResponse(int OrderId, OrderStatus Status, string Reason);
