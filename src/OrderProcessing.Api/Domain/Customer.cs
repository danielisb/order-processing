namespace OrderProcessing.Api.Domain;

public enum CustomerType { Regular, Preferred }

public sealed record Customer(int Id, string Name, CustomerType CustomerType);
