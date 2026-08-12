using MediatR;

namespace Fleet.Application.Vehicle.Commands.ModifyVehicle;

public record ModifyVehicleCommand(string VehicleId, string Status) : IRequest<Domain.Vehicles.Vehicle>;
