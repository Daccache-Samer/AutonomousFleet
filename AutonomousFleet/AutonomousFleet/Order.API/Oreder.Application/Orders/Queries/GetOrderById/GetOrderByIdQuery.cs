using MediatR;
using Oreder.Application.Dtos;

namespace Oreder.Application.Orders.Queries.GetOrderById;

public record GetOrderByIdQuery(string OrderId) : IRequest<Order.Domain.Order.Order?>;