using Microsoft.EntityFrameworkCore;

namespace Order.Infrastructure.Persistance;

public class OrderDbContext : DbContext
{
    public DbSet<Domain.Order.Order>  Orders { get; set; }
}