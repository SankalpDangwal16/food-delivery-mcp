namespace FoodDeliveryMcp.Server.Models.Common;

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