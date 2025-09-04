using FoodDeliveryMcp.Server.Models.Common;

namespace FoodDeliveryMcp.Server.Models.Orders;

public class Order
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string CustomerId { get; set; } = string.Empty;
    public string RestaurantId { get; set; } = string.Empty;
    public List<OrderItem> Items { get; set; } = new();
    public OrderStatus Status { get; set; }
    public DateTime OrderedAt { get; set; }
    public DateTime? EstimatedDeliveryTime { get; set; }
    public DateTime? ActualDeliveryTime { get; set; }
    public Address DeliveryAddress { get; set; } = new();
    public decimal SubTotal { get; set; }
    public decimal DeliveryFee { get; set; }
    public decimal Tax { get; set; }
    public decimal Tip { get; set; }
    public decimal Total { get; set; }
    public string? DriverId { get; set; }
    public PaymentMethod PaymentMethod { get; set; }
    public string? SpecialInstructions { get; set; }
    public List<OrderEvent> Events { get; set; } = new();
}