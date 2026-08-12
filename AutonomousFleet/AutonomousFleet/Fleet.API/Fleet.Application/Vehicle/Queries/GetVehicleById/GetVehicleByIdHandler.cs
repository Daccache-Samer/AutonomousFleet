using Fleet.Domain.Vehicles;

namespace Fleet.Application.Vehicle.Queries.GetVehicleById;

public class GetVehicleByIdHandler(IVehicleRepository vehicleRepository)
{
    public async Task<Domain.Vehicles.Vehicle?> Handle(GetVehicleByIdQuery request, CancellationToken cancellationToken)
    {

        var order = await vehicleRepository.GetVehicleByIdAsync(request.VehicleId, cancellationToken);
        
        return order;
    }
}