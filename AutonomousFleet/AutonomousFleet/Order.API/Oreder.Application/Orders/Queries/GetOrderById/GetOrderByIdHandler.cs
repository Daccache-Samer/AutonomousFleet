using MediatR;
using Order.Domain.Order;
using Oreder.Application.Dtos;

namespace Oreder.Application.Orders.Queries.GetOrderById;

public class GetOrderByIdHandler(IOrderRepository orderRepository) : IRequestHandler<GetOrderByIdQuery, Order.Domain.Order.Order?>
{
    public async Task<Order.Domain.Order.Order?> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
    {

        var order = await orderRepository.GetOrderByIdAsync(request.OrderId, cancellationToken);
        
        return order;
    }
}