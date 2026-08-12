using MediatR;
using Oreder.Application.Dtos;

namespace Oreder.Application.Orders.Queries.ListOrders;

public record ListOrdersQuery : IRequest<IReadOnlyList<Order.Domain.Order.Order>>;
