using FoodDeliveryMcp.Server.Models.Common;

namespace FoodDeliveryMcp.Server.Models.Delivery;

public class DeliveryDriver
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string VehicleType { get; set; } = string.Empty;
    public string LicensePlate { get; set; } = string.Empty;
    public DriverStatus Status { get; set; }
    public GeoLocation CurrentLocation { get; set; } = new();
    public double Rating { get; set; }
    public int CompletedDeliveries { get; set; }
    public List<string> CurrentOrderIds { get; set; } = new();
    public DateTime? LastActiveTime { get; set; }
    public DriverStats Stats { get; set; } = new();
}