using MediatR;
using Order.Domain.Order;
using Order.Infrastructure.Persistance;

namespace Oreder.Application.Orders.Commands.CreateOrder;

public class CreateOrderHandler(IOrderRepository orderRepository) : IRequestHandler<CreateOrderCommand,Order.Domain.Order.Order>
{
    public async Task<Order.Domain.Order.Order> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        var order = Order.Domain.Order.Order.Created(
            request.Description,
            request.Date);

        await orderRepository.AddOrderAsync(order, cancellationToken);

        return order;
    }
}