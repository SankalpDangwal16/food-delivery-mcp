using Xunit;
using FluentAssertions;
using FoodDeliveryMcp.Server.Services;
using FoodDeliveryMcp.Server.Models;

namespace FoodDeliveryMcp.Tests;

public class PricingServiceTests
{
    private readonly PricingService _pricingService;
    private readonly DataStore _dataStore;
    
    public PricingServiceTests()
    {
        _dataStore = new DataStore();
        _pricingService = new PricingService(_dataStore);
    }
    
    [Fact]
    public async Task CalculateSurgePricing_DuringPeakHours_ShouldIncreaseMultiplier()
    {
        var restaurant = _dataStore.Restaurants.First();
        var peakTime = new DateTime(2024, 1, 1, 12, 30, 0);
        var offPeakTime = new DateTime(2024, 1, 1, 15, 0, 0);
        
        var peakMultiplier = await _pricingService.CalculateSurgePriceAsync(restaurant.Id, peakTime);
        var offPeakMultiplier = await _pricingService.CalculateSurgePriceAsync(restaurant.Id, offPeakTime);
        
        peakMultiplier.Should().BeGreaterThan(offPeakMultiplier);
        peakMultiplier.Should().BeGreaterOrEqualTo(1.3m);
        peakMultiplier.Should().BeLessOrEqualTo(2.5m);
    }
    
    [Fact]
    public async Task CalculateSurgePricing_OnWeekend_ShouldIncreaseMultiplier()
    {
        var restaurant = _dataStore.Restaurants.First();
        var weekdayTime = new DateTime(2024, 1, 2, 14, 0, 0);
        var weekendTime = new DateTime(2024, 1, 5, 14, 0, 0);
        
        var weekdayMultiplier = await _pricingService.CalculateSurgePriceAsync(restaurant.Id, weekdayTime);
        var weekendMultiplier = await _pricingService.CalculateSurgePriceAsync(restaurant.Id, weekendTime);
        
        weekendMultiplier.Should().BeGreaterThan(weekdayMultiplier);
    }
    
    [Fact]
    public async Task CalculateDeliveryFee_BasedOnDistance_ShouldScaleAppropriately()
    {
        var orderTime = DateTime.UtcNow;
        
        var fee2km = await _pricingService.CalculateDeliveryFeeAsync(2, orderTime);
        var fee5km = await _pricingService.CalculateDeliveryFeeAsync(5, orderTime);
        var fee10km = await _pricingService.CalculateDeliveryFeeAsync(10, orderTime);
        var fee15km = await _pricingService.CalculateDeliveryFeeAsync(15, orderTime);
        
        fee5km.Should().BeGreaterThan(fee2km);
        fee10km.Should().BeGreaterThan(fee5km);
        fee15km.Should().BeGreaterThan(fee10km);
    }
    
    [Fact]
    public async Task CalculateDeliveryFee_WithPriority_ShouldAddExtraCharge()
    {
        var orderTime = DateTime.UtcNow;
        var distance = 5.0;
        
        var regularFee = await _pricingService.CalculateDeliveryFeeAsync(distance, orderTime, false);
        var priorityFee = await _pricingService.CalculateDeliveryFeeAsync(distance, orderTime, true);
        
        priorityFee.Should().BeGreaterThan(regularFee);
        (priorityFee - regularFee).Should().BeGreaterOrEqualTo(2.99m);
    }
    
    [Fact]
    public async Task ApplyDiscountCode_WithValidCode_ShouldApplyDiscount()
    {
        var order = new Order
        {
            SubTotal = 50m,
            DeliveryFee = 5m,
            Tax = 4m,
            Total = 59m
        };
        
        var result = await _pricingService.ApplyDiscountCodeAsync(order, "WELCOME10");
        
        result.Success.Should().BeTrue();
        result.DiscountAmount.Should().BeGreaterThan(0);
        result.DiscountAmount.Should().BeLessOrEqualTo(5m);
    }
    
    [Fact]
    public async Task ApplyDiscountCode_BelowMinimumOrder_ShouldFail()
    {
        var order = new Order
        {
            SubTotal = 10m,
            DeliveryFee = 3m,
            Tax = 1m,
            Total = 14m
        };
        
        var result = await _pricingService.ApplyDiscountCodeAsync(order, "WELCOME10");
        
        result.Success.Should().BeFalse();
        result.Message.Should().Contain("Minimum order amount");
    }
    
    [Fact]
    public async Task CalculateLoyaltyDiscount_ForDifferentTiers_ShouldVary()
    {
        var bronzeCustomer = new Customer { Id = "bronze-1", Loyalty = new LoyaltyProgram { Tier = "Bronze" } };
        var silverCustomer = new Customer { Id = "silver-1", Loyalty = new LoyaltyProgram { Tier = "Silver" } };
        var goldCustomer = new Customer { Id = "gold-1", Loyalty = new LoyaltyProgram { Tier = "Gold" } };
        
        _dataStore.Customers.AddRange(new[] { bronzeCustomer, silverCustomer, goldCustomer });
        
        var bronzeDiscount = await _pricingService.CalculateLoyaltyDiscountAsync(bronzeCustomer.Id);
        var silverDiscount = await _pricingService.CalculateLoyaltyDiscountAsync(silverCustomer.Id);
        var goldDiscount = await _pricingService.CalculateLoyaltyDiscountAsync(goldCustomer.Id);
        
        bronzeDiscount.DiscountPercentage.Should().Be(0);
        silverDiscount.DiscountPercentage.Should().Be(5);
        goldDiscount.DiscountPercentage.Should().Be(10);
    }
    
    [Fact]
    public async Task CalculateBundleDiscount_WithComboMeal_ShouldApplyDiscount()
    {
        var restaurant = _dataStore.Restaurants.First(r => r.Name == "Burger Barn");
        var burger = restaurant.Menu.First(m => m.Category == "Burgers");
        var fries = restaurant.Menu.First(m => m.Category == "Sides");
        
        restaurant.Menu.Add(new MenuItem
        {
            Id = "drink-1",
            Name = "Soda",
            Category = "Drinks",
            Price = 2.99m
        });
        
        var items = new List<OrderItem>
        {
            new OrderItem { MenuItemId = burger.Id, Quantity = 1 },
            new OrderItem { MenuItemId = fries.Id, Quantity = 1 },
            new OrderItem { MenuItemId = "drink-1", Quantity = 1 }
        };
        
        var bundleDiscount = await _pricingService.CalculateBundleDiscountAsync(items, restaurant.Id);
        
        bundleDiscount.Applied.Should().BeTrue();
        bundleDiscount.BundleName.Should().Be("Combo Meal");
        bundleDiscount.DiscountAmount.Should().Be(2.50m);
    }
}