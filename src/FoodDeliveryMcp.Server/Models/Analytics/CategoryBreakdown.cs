namespace FoodDeliveryMcp.Server.Models.Analytics;

public class CategoryBreakdown
{
    public string RestaurantId { get; set; } = string.Empty;
    public Dictionary<string, CategoryStats> Categories { get; set; } = new();
    public string MostPopularCategory { get; set; } = string.Empty;
    public string LeastPopularCategory { get; set; } = string.Empty;
}