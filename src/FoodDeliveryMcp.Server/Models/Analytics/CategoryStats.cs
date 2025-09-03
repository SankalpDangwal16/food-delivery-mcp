namespace FoodDeliveryMcp.Server.Models.Analytics;

public class CategoryStats
{
    public int ItemCount { get; set; }
    public decimal AveragePrice { get; set; }
    public decimal PercentageOfMenu { get; set; }
    public List<string> TopItems { get; set; } = new();
}