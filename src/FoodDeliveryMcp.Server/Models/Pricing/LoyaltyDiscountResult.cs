namespace FoodDeliveryMcp.Server.Models.Pricing;

public class LoyaltyDiscountResult
{
    public int DiscountPercentage { get; set; }
    public bool FreeDelivery { get; set; }
    public int PointsEarned { get; set; }
    public string CurrentTier { get; set; } = string.Empty;
}