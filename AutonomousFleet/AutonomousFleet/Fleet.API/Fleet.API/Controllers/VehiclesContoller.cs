using Fleet.API.Contarcts;
using Fleet.Application.Vehicle.Commands.ModifyVehicle;
using Fleet.Application.Vehicle.Commands.RegisterVehicle;
using Fleet.Application.Vehicle.Queries.GetVehicleById;
using Fleet.Application.Vehicle.Queries.ListVehicles;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Fleet.API.Controllers;

[ApiController]
[Route("api/vehicles")]
public class VehiclesController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] bool onlyAvailable = false)
    {
        var result = await mediator.Send(new ListVehiclesQuery());
        return Ok(result);
    }
    
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById([FromRoute] string id)
    {
        var result = await mediator.Send(new GetVehicleByIdQuery(id));
        return result is null ? NotFound($"Product with id '{id}' was not found.") : Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] RegisterVehicleRequest request, [FromQuery] string? culture,
        CancellationToken cancellationToken = default)
    {
        var command = new RegisterVehicleCommand(
            request.AssignedOrder,
            request.Status,
            request.BatteryMetrics,
            request.CoordinateTelemetry);

        var result = await mediator.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = result.VehicleId }, result);
    }
    
    [HttpPatch("{id}/state")]
    public async Task<IActionResult> UpdateQuantity([FromRoute] string id, [FromBody] ModifyVehicleRequest request,CancellationToken cancellationToken = default)
    {
        var result = await mediator.Send(new ModifyVehicleCommand(id, request.Status), cancellationToken);
        return Ok(result);
    }
}