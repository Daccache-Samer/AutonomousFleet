using MediatR;

namespace Fleet.Application.Vehicle.Queries.GetVehicleById;

public record GetVehicleByIdQuery(string VehicleId) : IRequest<Domain.Vehicles.Vehicle>;