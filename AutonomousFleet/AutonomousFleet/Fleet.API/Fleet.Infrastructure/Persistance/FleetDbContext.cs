using Fleet.Domain.Vehicles;
using Microsoft.EntityFrameworkCore;

namespace Fleet.Infrastructure.Persistance;

public class FleetDbContext : DbContext
{
    public DbSet<Vehicle> Vehicles  { get; set; }
}