namespace FoodDeliveryMcp.Server.Models;

public class Customer
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public List<Address> SavedAddresses { get; set; } = new();
    public Address? DefaultAddress { get; set; }
    public List<string> FavoriteRestaurantIds { get; set; } = new();
    public List<string> OrderHistory { get; set; } = new();
    public CustomerPreferences Preferences { get; set; } = new();
    public LoyaltyProgram Loyalty { get; set; } = new();
    public DateTime RegisteredAt { get; set; }
    public DateTime? LastOrderAt { get; set; }
}

public class CustomerPreferences
{
    public List<string> DietaryRestrictions { get; set; } = new();
    public List<string> FavoriteCuisines { get; set; } = new();
    public bool ReceivePromotions { get; set; }
    public bool ReceiveSmsNotifications { get; set; }
    public string DefaultPaymentMethod { get; set; } = string.Empty;
    public double DefaultTipPercentage { get; set; } = 0.15;
}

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

public enum RewardType
{
    PercentageDiscount,
    FixedDiscount,
    FreeDelivery,
    FreeItem,
    BonusPoints
}