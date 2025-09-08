namespace FoodDeliveryMcp.Server.Models.Customers;

public class Reward
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int PointsCost { get; set; }
    public RewardType Type { get; set; }
    public decimal Value { get; set; }
    public DateTime? ExpiresAt { get; set; }
}