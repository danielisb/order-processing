namespace OrderProcessing.Api.Domain;

public enum OrderStatus { Pending, Approved, Rejected, RequiresApproval }

public sealed class Order
{
    public int Id { get; }
    public int CustomerId { get; }
    public DateTimeOffset CreatedAt { get; } = DateTimeOffset.UtcNow;
    public IReadOnlyList<OrderItem> Items { get; }
    public OrderStatus Status { get; private set; } = OrderStatus.Pending;

    public Order(int id, int customerId, IEnumerable<OrderItem> items)
    {
        Id = id;
        CustomerId = customerId;
        Items = Array.AsReadOnly(items.ToArray());
    }

    public void ApplyDecision(OrderStatus decision)
    {
        if (decision is not (OrderStatus.Approved or OrderStatus.Rejected or OrderStatus.RequiresApproval))
            throw new ArgumentException("Invalid approval decision.", nameof(decision));
        Status = decision;
    }
}
