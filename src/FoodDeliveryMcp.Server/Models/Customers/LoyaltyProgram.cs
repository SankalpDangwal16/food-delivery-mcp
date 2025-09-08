namespace FoodDeliveryMcp.Server.Models.Customers;

public class LoyaltyProgram
{
    public int Points { get; set; }
    public string Tier { get; set; } = "Bronze";
    public int OrdersThisMonth { get; set; }
    public decimal SpentThisMonth { get; set; }
    public List<Reward> AvailableRewards { get; set; } = new();
    public List<string> RedeemedRewardIds { get; set; } = new();
    public DateTime LastResetDate { get; set; } = DateTime.UtcNow;
}