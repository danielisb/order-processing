namespace OrderProcessing.Api.Domain;

public sealed record OrderItem(int Id, int OrderId, string ProductName, int Quantity, decimal UnitPrice)
{
    public decimal Subtotal => Quantity * UnitPrice;
}
