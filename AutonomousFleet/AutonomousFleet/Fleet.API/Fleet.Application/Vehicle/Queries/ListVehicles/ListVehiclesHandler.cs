using Fleet.Domain.Vehicles;
using MediatR;

namespace Fleet.Application.Vehicle.Queries.ListVehicles;

public class ListVehiclesHandler(IVehicleRepository productRepository)
    : IRequestHandler<ListVehiclesQuery, IReadOnlyList<Domain.Vehicles.Vehicle>>
{
        public async Task<IReadOnlyList<Domain.Vehicles.Vehicle>> Handle(ListVehiclesQuery request, CancellationToken cancellationToken)
        {
            var orders = await productRepository.GetAllVehiclesAsync(cancellationToken);

            return orders;
        }
}