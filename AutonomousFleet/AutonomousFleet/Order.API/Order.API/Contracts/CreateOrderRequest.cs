namespace Order.API.Contracts;

public class CreateOrderRequest
{
    public string Description { set; get; } = string.Empty;
    public DateTime Date { set; get; }
}