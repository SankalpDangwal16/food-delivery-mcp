namespace FoodDeliveryMcp.Server.Models.Customers;

public class CustomerPreferences
{
    public List<string> DietaryRestrictions { get; set; } = new();
    public List<string> FavoriteCuisines { get; set; } = new();
    public bool ReceivePromotions { get; set; }
    public bool ReceiveSmsNotifications { get; set; }
    public string DefaultPaymentMethod { get; set; } = string.Empty;
    public double DefaultTipPercentage { get; set; } = 0.15;
}