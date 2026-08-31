namespace Order.Domain.Order;

public interface IOrderRepository
{
    Task<Order?> GetOrderByIdAsync(string id, CancellationToken ct = default);
    Task<IReadOnlyList<Order>> GetAllOrdersAsync(CancellationToken ct = default);
    Task AddOrderAsync(Order entity, CancellationToken ct = default);
}