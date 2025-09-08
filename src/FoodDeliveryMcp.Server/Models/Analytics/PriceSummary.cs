namespace FoodDeliveryMcp.Server.Models.Analytics;

public class PriceSummary
{
    public string RestaurantId { get; set; } = string.Empty;
    public decimal AveragePrice { get; set; }
    public MenuItemSummary? MostExpensive { get; set; }
    public MenuItemSummary? LeastExpensive { get; set; }
    public Dictionary<string, decimal> PriceByCategory { get; set; } = new();
    public decimal MedianPrice { get; set; }
    public int TotalItems { get; set; }
}