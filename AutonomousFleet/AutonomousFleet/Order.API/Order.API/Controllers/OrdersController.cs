using MediatR;
using Microsoft.AspNetCore.Mvc;
using Order.API.Contracts;
using Oreder.Application.Orders.Commands.CreateOrder;
using Oreder.Application.Orders.Queries.GetOrderById;
using Oreder.Application.Orders.Queries.ListOrders;

namespace Order.API.Controllers;

[ApiController]
[Route("api/orders")]
public class OrdersController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] bool onlyAvailable = false)
    {
        var result = await mediator.Send(new ListOrdersQuery());
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById([FromRoute] string id)
    {
        var result = await mediator.Send(new GetOrderByIdQuery(id));
        return result is null ? NotFound($"Product with id '{id}' was not found.") : Ok(result);
    }
    
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateOrderRequest request,[FromQuery] string? culture,CancellationToken cancellationToken = default)
    {
        var command = new CreateOrderCommand(
            request.Description, request.Date);

        var result = await mediator.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = result.OrderId }, result);
    }
    
    
}