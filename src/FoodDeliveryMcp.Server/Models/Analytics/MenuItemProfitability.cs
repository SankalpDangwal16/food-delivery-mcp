using FoodDeliveryMcp.Server.Models.Restaurants;

namespace FoodDeliveryMcp.Server.Models.Analytics;

public class MenuItemProfitability
{
    public MenuItem Item { get; set; } = new();
    public decimal EstimatedMargin { get; set; }
    public decimal MarginPercentage { get; set; }
    public string ProfitabilityRating { get; set; } = string.Empty; // "High", "Medium", "Low"
}