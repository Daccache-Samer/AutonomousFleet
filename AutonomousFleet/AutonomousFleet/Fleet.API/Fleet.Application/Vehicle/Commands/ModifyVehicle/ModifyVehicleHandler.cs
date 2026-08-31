using Fleet.Domain.Vehicles;
using MediatR;

namespace Fleet.Application.Vehicle.Commands.ModifyVehicle;

public class ModifyVehicleHandler(IVehicleRepository vehicleRepository)
    : IRequestHandler<ModifyVehicleCommand, Domain.Vehicles.Vehicle>
{
    public async Task<Domain.Vehicles.Vehicle> Handle(ModifyVehicleCommand request, CancellationToken cancellationToken)
    {
        var vehicle = await vehicleRepository.GetVehicleByIdAsync(request.VehicleId, cancellationToken);
        vehicle?.UpdateStatus(request.Status);
        if (vehicle != null) await vehicleRepository.UpdateAsync(vehicle, cancellationToken);

        return vehicle ?? throw new InvalidOperationException();
    }
}
