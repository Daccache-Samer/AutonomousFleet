using MediatR;
using Order.Domain.Order;
using Oreder.Application.Dtos;

namespace Oreder.Application.Orders.Queries.ListOrders;

public class ListOrderHandler(IOrderRepository productRepository)
    : IRequestHandler<ListOrdersQuery, IReadOnlyList<Order.Domain.Order.Order>>
{
    public async Task<IReadOnlyList<Order.Domain.Order.Order>> Handle(ListOrdersQuery request, CancellationToken cancellationToken)
    {
        var orders = await productRepository.GetAllOrdersAsync(cancellationToken);

        return orders;
    }
}