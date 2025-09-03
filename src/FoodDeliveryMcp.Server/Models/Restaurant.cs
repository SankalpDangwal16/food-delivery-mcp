namespace FoodDeliveryMcp.Server.Models;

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

public class Address
{
    public string Street { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string ZipCode { get; set; } = string.Empty;
}

public class GeoLocation
{
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    
    public double DistanceTo(GeoLocation other)
    {
        const double R = 6371;
        var dLat = ToRadians(other.Latitude - Latitude);
        var dLon = ToRadians(other.Longitude - Longitude);
        var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                Math.Cos(ToRadians(Latitude)) * Math.Cos(ToRadians(other.Latitude)) *
                Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
        var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        return R * c;
    }
    
    private static double ToRadians(double deg) => deg * (Math.PI / 180);
}