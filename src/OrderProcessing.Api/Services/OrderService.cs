using OrderProcessing.Api.Contracts;
using OrderProcessing.Api.Domain;
using OrderProcessing.Api.Infrastructure;

namespace OrderProcessing.Api.Services;

public sealed class OrderService(IOrderRepository repository, IEnumerable<PricingStrategy> strategies, IApprovalClient approvalClient)
{
    private readonly Dictionary<CustomerType, PricingStrategy> _pricing = strategies.ToDictionary(s => s.CustomerType);

    public OrderResponse Create(CreateOrderRequest request)
    {
        if ((request.CustomerId is null) == (request.Customer is null))
            throw new OrderValidationException("Provide either customerId or a new customer, not both.");
        if (request.Items is not { Count: > 0 })
            throw new OrderValidationException("At least one item is required.");
        foreach (var item in request.Items)
        {
            if (item is null || string.IsNullOrWhiteSpace(item.ProductName) || item.Quantity <= 0 || item.UnitPrice <= 0)
                throw new OrderValidationException("Each item requires a product name, positive quantity and positive unit price.");
        }

        Customer customer;
        Customer? newCustomer = null;
        if (request.CustomerId is int customerId)
        {
            if (customerId <= 0) throw new OrderValidationException("customerId must be positive.");
            customer = repository.FindCustomer(customerId) ?? throw new ResourceNotFoundException("Customer not found.");
        }
        else
        {
            var input = request.Customer!;
            if (string.IsNullOrWhiteSpace(input.Name) || input.CustomerType is null || !Enum.IsDefined(input.CustomerType.Value))
                throw new OrderValidationException("Customer name and a valid customer type are required.");
            customer = newCustomer = new Customer(repository.NextCustomerId(), input.Name.Trim(), input.CustomerType.Value);
        }

        var id = repository.NextOrderId();
        var items = request.Items.Select(item => new OrderItem(repository.NextItemId(), id,
            item!.ProductName!.Trim(), item.Quantity, item.UnitPrice));
        var order = new Order(id, customer.Id, items);
        OrderResponse result;
        try { result = ToResponse(order, customer); }
        catch (OverflowException) { throw new OrderValidationException("Order amount exceeds the supported numeric range."); }
        repository.Add(order, newCustomer);
        return result;
    }

    public OrderResponse Get(int id)
    {
        var order = FindOrder(id);
        var customer = repository.FindCustomer(order.CustomerId) ?? throw new ResourceNotFoundException("Customer not found.");
        return ToResponse(order, customer);
    }

    public async Task<ProcessOrderResponse> ProcessAsync(int id, CancellationToken cancellationToken)
    {
        var order = FindOrder(id);
        var result = await approvalClient.EvaluateAsync(id, cancellationToken);
        // Validate the integration contract, not the workflow's business rules.
        if (result.OrderId != id || string.IsNullOrWhiteSpace(result.Reason))
            throw new ApprovalUnavailableException("Approval response did not match the requested order or lacked a reason.");
        var status = result.Decision switch
        {
            "Approved" => OrderStatus.Approved,
            "Rejected" => OrderStatus.Rejected,
            "RequiresApproval" => OrderStatus.RequiresApproval,
            _ => throw new ApprovalUnavailableException("Approval workflow returned an unknown decision.")
        };
        order.ApplyDecision(status);
        return new ProcessOrderResponse(id, status, result.Reason);
    }

    private Order FindOrder(int id) => repository.FindOrder(id) ?? throw new ResourceNotFoundException("Order not found.");

    private OrderResponse ToResponse(Order order, Customer customer) => new(order.Id, customer.Id, customer.Name,
        customer.CustomerType, order.Status, order.CreatedAt, order.Items,
        _pricing[customer.CustomerType].CalculateTotal(order.Items));
}
