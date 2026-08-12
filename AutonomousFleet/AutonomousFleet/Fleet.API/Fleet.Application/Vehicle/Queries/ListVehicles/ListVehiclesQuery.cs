using MediatR;

namespace Fleet.Application.Vehicle.Queries.ListVehicles;

public record ListVehiclesQuery : IRequest<IReadOnlyList<Domain.Vehicles.Vehicle>>;