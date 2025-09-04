namespace FoodDeliveryMcp.Server.Models.Orders;

public class OrderItem
{
    public string MenuItemId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalPrice => Quantity * UnitPrice;
    public List<string> Modifications { get; set; } = new();
}