namespace FoodDeliveryMcp.Server.Models.Analytics;

public class PreparationAnalysis
{
    public string RestaurantId { get; set; } = string.Empty;
    public double AveragePreparationMinutes { get; set; }
    public List<MenuItemSummary> LongestPrepItems { get; set; } = new();
    public List<MenuItemSummary> QuickPrepItems { get; set; } = new();
    public Dictionary<string, double> AveragePrepByCategory { get; set; } = new();
    public List<string> Bottlenecks { get; set; } = new();
}