namespace FoodDeliveryMcp.Server.Models.Delivery;

public class DriverStats
{
    public double AverageDeliveryTimeMinutes { get; set; }
    public double AverageRating { get; set; }
    public int TotalDeliveries { get; set; }
    public int DeliveriesToday { get; set; }
    public decimal EarningsToday { get; set; }
    public double AcceptanceRate { get; set; }
    public DateTime LastResetDate { get; set; } = DateTime.UtcNow;
}