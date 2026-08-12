namespace Order.Domain.Order;

public class Order
{
    public string OrderId { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime Date { get; set; }

    public static Order Created(
        string description,
        DateTime expiryDate)
    {
        return new Order
        {
            OrderId = Guid.NewGuid().ToString(),
            Description = description,
            Date = expiryDate,
        };
    }
    public static Order Queued(
        Order order)
    {
        return order;
    }
    public static Order Assigned(
        Order order)
    {
        return order;
    }
    public static Order Running(
        Order order)
    {
        return order;
    }
    public static Order Completed(
        Order order)
    {
        return order;
    }
    public static Order Failed(
        Order order)
    {
        return order;
    }
    public static Order Cancelled(
        Order order)
    {
        return order;
    }
}


