using FoodDeliveryMcp.Server.Models.Common;

namespace FoodDeliveryMcp.Server.Models.Customers;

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