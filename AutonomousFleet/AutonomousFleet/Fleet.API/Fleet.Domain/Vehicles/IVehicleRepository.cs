namespace Fleet.Domain.Vehicles;

public interface IVehicleRepository
{
    Task<Vehicle?> GetVehicleByIdAsync(string id, CancellationToken ct = default);
    Task<IReadOnlyList<Vehicle>> GetAllVehiclesAsync(CancellationToken ct = default);
    Task AddVehicleAsync(Vehicle entity, CancellationToken ct = default);
    Task UpdateAsync(Vehicle entity, CancellationToken ct = default);
}