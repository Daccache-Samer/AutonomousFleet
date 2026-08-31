using Microsoft.EntityFrameworkCore;
using Order.Domain.Order;

namespace Order.Infrastructure.Persistance;

public class OrderRepository(OrderDbContext context) : IOrderRepository
{
    public async Task<Domain.Order.Order?> GetOrderByIdAsync(string id, CancellationToken ct = default)
    {
        return await context.Orders.FirstOrDefaultAsync(p => p.OrderId == id, ct);
    }

    public async Task<IReadOnlyList<Domain.Order.Order>> GetAllOrdersAsync(CancellationToken ct = default)
    {
        return await context.Orders.AsNoTracking().ToListAsync(ct);
    }

    public async Task AddOrderAsync(Domain.Order.Order order, CancellationToken ct = default)
    {
        await context.Orders.AddAsync(order, ct);
        await context.SaveChangesAsync(ct);
    }
}