namespace Oreder.Application.Dtos;

public record OrderDto(string OrderId, string Description, DateTime Date)
{
    public static OrderDto FromDomain(Order.Domain.Order.Order order) => new(
        order.OrderId,
        order.Description,
        order.Date
    );
}


