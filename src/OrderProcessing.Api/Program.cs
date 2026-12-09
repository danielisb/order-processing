using System.Text.Json.Serialization;
using OrderProcessing.Api.Domain;
using OrderProcessing.Api.Infrastructure;
using OrderProcessing.Api.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers().AddJsonOptions(options =>
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false)));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<IOrderRepository, InMemoryOrderRepository>();
builder.Services.AddSingleton<PricingStrategy, RegularPricing>();
builder.Services.AddSingleton<PricingStrategy, PreferredCustomerPricing>();
builder.Services.AddScoped<OrderService>();
builder.Services.AddHttpClient<IApprovalClient, NodeRedApprovalClient>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["NodeRed:BaseUrl"] ?? "http://127.0.0.1:1880/");
    client.Timeout = TimeSpan.FromSeconds(10);
});
var app = builder.Build();
app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();
app.Run();
