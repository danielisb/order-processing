using OrderProcessing.Api.Domain;

namespace OrderProcessing.Api.Infrastructure;

public interface IOrderRepository
{
    int NextCustomerId();
    int NextOrderId();
    int NextItemId();
    Customer? FindCustomer(int id);
    Order? FindOrder(int id);
    void Add(Order order, Customer? newCustomer);
}
