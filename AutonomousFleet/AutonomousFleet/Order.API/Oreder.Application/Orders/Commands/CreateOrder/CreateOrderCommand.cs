using MediatR;

namespace Oreder.Application.Orders.Commands.CreateOrder;

public record CreateOrderCommand(
    string Description,
    DateTime Date
    ) : IRequest<Order.Domain.Order.Order>;