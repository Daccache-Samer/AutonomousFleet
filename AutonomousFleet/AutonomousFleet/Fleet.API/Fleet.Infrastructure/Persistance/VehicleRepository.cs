using Fleet.Domain.Vehicles;
using Microsoft.EntityFrameworkCore;

namespace Fleet.Infrastructure.Persistance;

public class VehicleRepository(FleetDbContext context) : IVehicleRepository
{
    public async Task<Vehicle?> GetVehicleByIdAsync(string id, CancellationToken ct = default)
    {
        return await context.Vehicles.FirstOrDefaultAsync(p => p.VehicleId == id, ct);
    }

    public async Task<IReadOnlyList<Vehicle>> GetAllVehiclesAsync(CancellationToken ct = default)
    {
        return await context.Vehicles.AsNoTracking().ToListAsync(ct);
    }

    public async Task AddVehicleAsync(Vehicle vehicle, CancellationToken ct = default)
    {
        await context.Vehicles.AddAsync(vehicle, ct);
        await context.SaveChangesAsync(ct);
    }
    public async Task UpdateAsync(Vehicle vehicle, CancellationToken ct = default)
    {
        context.Update(vehicle);
        await context.SaveChangesAsync(ct);
    }
}