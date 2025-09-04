namespace FoodDeliveryMcp.Server.Models.Orders;

public class OrderEvent
{
    public DateTime Timestamp { get; set; }
    public OrderStatus Status { get; set; }
    public string Description { get; set; } = string.Empty;
}