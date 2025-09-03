using FoodDeliveryMcp.Server.Models;

namespace FoodDeliveryMcp.Server.Services;

public class PricingService
{
    private readonly DataStore _dataStore;
    
    public PricingService(DataStore dataStore)
    {
        _dataStore = dataStore;
    }
    
    public async Task<decimal> CalculateSurgePriceAsync(string restaurantId, DateTime orderTime)
    {
        var baseMultiplier = 1.0m;
        
        var hourOfDay = orderTime.Hour;
        var dayOfWeek = orderTime.DayOfWeek;
        
        if ((hourOfDay >= 12 && hourOfDay <= 13) || (hourOfDay >= 18 && hourOfDay <= 20))
        {
            baseMultiplier *= 1.3m;
        }
        
        if (dayOfWeek == DayOfWeek.Friday || dayOfWeek == DayOfWeek.Saturday)
        {
            baseMultiplier *= 1.2m;
        }
        
        var activeOrders = _dataStore.Orders
            .Where(o => o.RestaurantId == restaurantId &&
                       o.Status != OrderStatus.Delivered &&
                       o.Status != OrderStatus.Cancelled)
            .Count();
        
        if (activeOrders > 10)
        {
            baseMultiplier *= 1.5m;
        }
        else if (activeOrders > 5)
        {
            baseMultiplier *= 1.25m;
        }
        
        var availableDrivers = _dataStore.Drivers
            .Count(d => d.Status == DriverStatus.Available);
        
        if (availableDrivers < 3)
        {
            baseMultiplier *= 1.4m;
        }
        else if (availableDrivers < 5)
        {
            baseMultiplier *= 1.2m;
        }
        
        return await Task.FromResult(Math.Min(baseMultiplier, 2.5m));
    }
    
    public async Task<decimal> CalculateDeliveryFeeAsync(double distanceKm, DateTime orderTime, bool isPriority = false)
    {
        var baseFee = 2.99m;
        
        var distanceFee = distanceKm switch
        {
            <= 2 => 0m,
            <= 5 => 1.50m,
            <= 10 => 3.00m,
            _ => 5.00m + ((decimal)distanceKm - 10) * 0.50m
        };
        
        var surgeMultiplier = await CalculateSurgePriceAsync("", orderTime);
        
        var totalFee = (baseFee + distanceFee) * surgeMultiplier;
        
        if (isPriority)
        {
            totalFee += 2.99m;
        }
        
        return Math.Round(totalFee, 2);
    }
    
    public async Task<DiscountResult> ApplyDiscountCodeAsync(Order order, string discountCode)
    {
        var discount = GetDiscountByCode(discountCode);
        if (discount == null)
        {
            return new DiscountResult 
            { 
                Success = false, 
                Message = "Invalid discount code" 
            };
        }
        
        if (discount.MinimumOrderAmount > order.SubTotal)
        {
            return new DiscountResult 
            { 
                Success = false, 
                Message = $"Minimum order amount of ${discount.MinimumOrderAmount} required" 
            };
        }
        
        if (discount.ExpiresAt < DateTime.UtcNow)
        {
            return new DiscountResult 
            { 
                Success = false, 
                Message = "Discount code has expired" 
            };
        }
        
        decimal discountAmount = discount.Type switch
        {
            DiscountType.Percentage => order.SubTotal * (discount.Value / 100),
            DiscountType.FixedAmount => discount.Value,
            DiscountType.FreeDelivery => order.DeliveryFee,
            _ => 0
        };
        
        discountAmount = Math.Min(discountAmount, discount.MaxDiscountAmount ?? discountAmount);
        
        return await Task.FromResult(new DiscountResult
        {
            Success = true,
            DiscountAmount = discountAmount,
            Message = $"Discount applied: ${discountAmount:F2} off"
        });
    }
    
    public async Task<LoyaltyDiscountResult> CalculateLoyaltyDiscountAsync(string customerId)
    {
        var customer = _dataStore.Customers.FirstOrDefault(c => c.Id == customerId);
        if (customer == null)
        {
            return new LoyaltyDiscountResult { DiscountPercentage = 0 };
        }
        
        var discountPercentage = customer.Loyalty.Tier switch
        {
            "Bronze" => 0,
            "Silver" => 5,
            "Gold" => 10,
            "Platinum" => 15,
            _ => 0
        };
        
        var freeDelivery = customer.Loyalty.OrdersThisMonth >= 10;
        
        return await Task.FromResult(new LoyaltyDiscountResult
        {
            DiscountPercentage = discountPercentage,
            FreeDelivery = freeDelivery,
            PointsEarned = 10,
            CurrentTier = customer.Loyalty.Tier
        });
    }
    
    public async Task<decimal> CalculateDynamicPricingAsync(MenuItem item, DateTime orderTime)
    {
        var basePrice = item.Price;
        var adjustedPrice = basePrice;
        
        var hourOfDay = orderTime.Hour;
        if (hourOfDay >= 14 && hourOfDay <= 17)
        {
            adjustedPrice *= 0.85m;
        }
        
        var dayOfWeek = orderTime.DayOfWeek;
        if (dayOfWeek == DayOfWeek.Tuesday)
        {
            adjustedPrice *= 0.90m;
        }
        
        var itemOrderCount = _dataStore.Orders
            .Where(o => o.OrderedAt > DateTime.UtcNow.AddHours(-4))
            .SelectMany(o => o.Items)
            .Count(i => i.MenuItemId == item.Id);
        
        if (itemOrderCount > 20)
        {
            adjustedPrice *= 1.10m;
        }
        
        return await Task.FromResult(Math.Round(adjustedPrice, 2));
    }
    
    public async Task<BundleDiscount> CalculateBundleDiscountAsync(List<OrderItem> items, string restaurantId)
    {
        var restaurant = _dataStore.Restaurants.FirstOrDefault(r => r.Id == restaurantId);
        if (restaurant == null) return new BundleDiscount();
        
        var bundleDiscount = new BundleDiscount();
        
        var hasBurger = items.Any(i => restaurant.Menu.Any(m => m.Id == i.MenuItemId && m.Category == "Burgers"));
        var hasFries = items.Any(i => restaurant.Menu.Any(m => m.Id == i.MenuItemId && m.Category == "Sides"));
        var hasDrink = items.Any(i => restaurant.Menu.Any(m => m.Id == i.MenuItemId && m.Category == "Drinks"));
        
        if (hasBurger && hasFries && hasDrink)
        {
            bundleDiscount.BundleName = "Combo Meal";
            bundleDiscount.DiscountAmount = 2.50m;
            bundleDiscount.Applied = true;
        }
        
        var pizzaCount = items
            .Where(i => restaurant.Menu.Any(m => m.Id == i.MenuItemId && m.Category == "Pizza"))
            .Sum(i => i.Quantity);
        
        if (pizzaCount >= 3)
        {
            bundleDiscount.BundleName = "Pizza Party";
            bundleDiscount.DiscountAmount = 5.00m;
            bundleDiscount.Applied = true;
        }
        
        return await Task.FromResult(bundleDiscount);
    }
    
    private Discount? GetDiscountByCode(string code)
    {
        var discounts = new List<Discount>
        {
            new Discount
            {
                Code = "WELCOME10",
                Type = DiscountType.Percentage,
                Value = 10,
                MinimumOrderAmount = 20,
                MaxDiscountAmount = 5,
                ExpiresAt = DateTime.UtcNow.AddMonths(1)
            },
            new Discount
            {
                Code = "FREEDEL",
                Type = DiscountType.FreeDelivery,
                Value = 0,
                MinimumOrderAmount = 30,
                ExpiresAt = DateTime.UtcNow.AddDays(7)
            },
            new Discount
            {
                Code = "SAVE5",
                Type = DiscountType.FixedAmount,
                Value = 5,
                MinimumOrderAmount = 25,
                ExpiresAt = DateTime.UtcNow.AddDays(30)
            }
        };
        
        return discounts.FirstOrDefault(d => d.Code.Equals(code, StringComparison.OrdinalIgnoreCase));
    }
}

public class DiscountResult
{
    public bool Success { get; set; }
    public decimal DiscountAmount { get; set; }
    public string Message { get; set; } = string.Empty;
}

public class LoyaltyDiscountResult
{
    public int DiscountPercentage { get; set; }
    public bool FreeDelivery { get; set; }
    public int PointsEarned { get; set; }
    public string CurrentTier { get; set; } = string.Empty;
}

public class BundleDiscount
{
    public string BundleName { get; set; } = string.Empty;
    public decimal DiscountAmount { get; set; }
    public bool Applied { get; set; }
}

public class Discount
{
    public string Code { get; set; } = string.Empty;
    public DiscountType Type { get; set; }
    public decimal Value { get; set; }
    public decimal MinimumOrderAmount { get; set; }
    public decimal? MaxDiscountAmount { get; set; }
    public DateTime ExpiresAt { get; set; }
}

public enum DiscountType
{
    Percentage,
    FixedAmount,
    FreeDelivery
}