using MediatR;

namespace Fleet.Application.Vehicle.Commands.RegisterVehicle;

public record RegisterVehicleCommand(
    string AssignedOrder,
    string Status,
    string BatteryMetrics,
    string CoordinateTelemetry) : IRequest<Domain.Vehicles.Vehicle>;