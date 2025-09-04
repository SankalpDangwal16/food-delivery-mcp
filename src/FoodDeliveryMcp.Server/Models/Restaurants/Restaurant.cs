using FoodDeliveryMcp.Server.Models.Common;

namespace FoodDeliveryMcp.Server.Models.Restaurants;

public class Restaurant
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = string.Empty;
    public string Cuisine { get; set; } = string.Empty;
    public Address Address { get; set; } = new();
    public double Rating { get; set; }
    public bool IsOpen { get; set; }
    public TimeSpan OpenTime { get; set; }
    public TimeSpan CloseTime { get; set; }
    public double DeliveryFee { get; set; }
    public int EstimatedDeliveryMinutes { get; set; }
    public List<MenuItem> Menu { get; set; } = new();
    public GeoLocation Location { get; set; } = new();
}