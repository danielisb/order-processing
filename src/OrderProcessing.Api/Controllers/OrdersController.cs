using Microsoft.AspNetCore.Mvc;
using OrderProcessing.Api.Contracts;
using OrderProcessing.Api.Services;

namespace OrderProcessing.Api.Controllers;

[ApiController]
[Route("api/orders")]
public sealed class OrdersController(OrderService orders, ILogger<OrdersController> logger) : ControllerBase
{
    [HttpPost]
    public ActionResult<OrderResponse> Create(CreateOrderRequest request)
    {
        try
        {
            var order = orders.Create(request);
            return CreatedAtAction(nameof(Get), new { id = order.Id }, order);
        }
        catch (OrderValidationException ex) { return Problem(statusCode: 400, title: "Invalid order", detail: ex.Message); }
        catch (ResourceNotFoundException ex) { return Problem(statusCode: 404, title: "Not found", detail: ex.Message); }
    }

    [HttpGet("{id:int}")]
    public ActionResult<OrderResponse> Get(int id)
    {
        try { return Ok(orders.Get(id)); }
        catch (ResourceNotFoundException ex) { return Problem(statusCode: 404, title: "Not found", detail: ex.Message); }
    }

    [HttpPost("{id:int}/process")]
    public async Task<ActionResult<ProcessOrderResponse>> Process(int id, CancellationToken cancellationToken)
    {
        try { return Ok(await orders.ProcessAsync(id, cancellationToken)); }
        catch (ResourceNotFoundException ex) { return Problem(statusCode: 404, title: "Not found", detail: ex.Message); }
        catch (ApprovalUnavailableException ex)
        {
            logger.LogWarning(ex, "Could not process order {OrderId}", id);
            return Problem(statusCode: 502, title: "Approval workflow failed", detail: ex.Message + " Order status was not changed.");
        }
    }
}
