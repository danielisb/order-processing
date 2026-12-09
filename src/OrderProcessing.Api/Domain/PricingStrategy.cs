namespace OrderProcessing.Api.Domain;

public abstract class PricingStrategy
{
    public abstract CustomerType CustomerType { get; }
    public abstract decimal CalculateTotal(IReadOnlyList<OrderItem> items);

    protected static decimal Subtotal(IReadOnlyList<OrderItem> items) => items.Sum(item => item.Subtotal);
    protected static decimal Round(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);
}

public sealed class RegularPricing : PricingStrategy
{
    public override CustomerType CustomerType => global::OrderProcessing.Api.Domain.CustomerType.Regular;
    public override decimal CalculateTotal(IReadOnlyList<OrderItem> items) => Round(Subtotal(items));
}

public sealed class PreferredCustomerPricing : PricingStrategy
{
    public override CustomerType CustomerType => global::OrderProcessing.Api.Domain.CustomerType.Preferred;
    public override decimal CalculateTotal(IReadOnlyList<OrderItem> items) => Round(Subtotal(items) * 0.90m);
}
