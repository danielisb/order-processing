using OrderProcessing.Api.Domain;

namespace OrderProcessing.Api.Infrastructure;

public sealed class InMemoryOrderRepository : IOrderRepository
{
    private readonly object _gate = new();
    private readonly Dictionary<int, Customer> _customers = new();
    private readonly Dictionary<int, Order> _orders = new();
    private int _customerId, _orderId, _itemId;

    public int NextCustomerId() => Interlocked.Increment(ref _customerId);
    public int NextOrderId() => Interlocked.Increment(ref _orderId);
    public int NextItemId() => Interlocked.Increment(ref _itemId);

    public Customer? FindCustomer(int id)
    {
        lock (_gate) return _customers.GetValueOrDefault(id);
    }

    public Order? FindOrder(int id)
    {
        lock (_gate) return _orders.GetValueOrDefault(id);
    }

    public void Add(Order order, Customer? newCustomer)
    {
        lock (_gate)
        {
            if (newCustomer is not null) _customers.Add(newCustomer.Id, newCustomer);
            _orders.Add(order.Id, order);
        }
    }
}
