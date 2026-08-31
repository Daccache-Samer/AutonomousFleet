using Fleet.Domain.Vehicles;

namespace Fleet.Application.Vehicle.Commands.RegisterVehicle;

public class RegisterVehicleHandler(IVehicleRepository vehicleRepository)
{
    
    public async Task<Domain.Vehicles.Vehicle> Handle(RegisterVehicleCommand request, CancellationToken cancellationToken)
    {
        var order = Domain.Vehicles.Vehicle.Created(
            request.AssignedOrder,
            request.Status,
            request.BatteryMetrics,
            request.CoordinateTelemetry);

        await vehicleRepository.AddVehicleAsync(order, cancellationToken);

        return order;
    }
}