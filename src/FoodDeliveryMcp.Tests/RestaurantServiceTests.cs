using Xunit;
using FluentAssertions;
using FoodDeliveryMcp.Server.Services;
using FoodDeliveryMcp.Server.Models;

namespace FoodDeliveryMcp.Tests;

public class RestaurantServiceTests
{
    private readonly RestaurantService _restaurantService;
    private readonly DataStore _dataStore;
    
    public RestaurantServiceTests()
    {
        _dataStore = new DataStore();
        _restaurantService = new RestaurantService(_dataStore);
    }
    
    [Fact]
    public async Task GetAllRestaurants_ShouldReturnAllRestaurants()
    {
        var restaurants = await _restaurantService.GetAllRestaurantsAsync();
        
        restaurants.Should().NotBeNull();
        restaurants.Should().HaveCountGreaterThan(0);
        restaurants.Should().Contain(r => r.Name == "Pizza Palace");
    }
    
    [Fact]
    public async Task SearchRestaurants_ByCuisine_ShouldReturnMatchingRestaurants()
    {
        var restaurants = await _restaurantService.SearchRestaurantsAsync(cuisine: "Italian");
        
        restaurants.Should().NotBeEmpty();
        restaurants.Should().OnlyContain(r => r.Cuisine.Contains("Italian", StringComparison.OrdinalIgnoreCase));
    }
    
    [Fact]
    public async Task SearchRestaurants_ByMinRating_ShouldReturnHighRatedRestaurants()
    {
        var minRating = 4.5;
        var restaurants = await _restaurantService.SearchRestaurantsAsync(minRating: minRating);
        
        restaurants.Should().NotBeEmpty();
        restaurants.Should().OnlyContain(r => r.Rating >= minRating);
    }
    
    [Fact]
    public async Task GetNearbyRestaurants_ShouldReturnRestaurantsWithinRadius()
    {
        var latitude = 37.7749;
        var longitude = -122.4194;
        var radiusKm = 5;
        
        var restaurants = await _restaurantService.GetNearbyRestaurantsAsync(latitude, longitude, radiusKm);
        
        restaurants.Should().NotBeEmpty();
        foreach (var restaurant in restaurants)
        {
            var distance = new GeoLocation { Latitude = latitude, Longitude = longitude }
                .DistanceTo(restaurant.Location);
            distance.Should().BeLessOrEqualTo(radiusKm);
        }
    }
    
    [Fact]
    public async Task CreateRestaurant_ShouldAddNewRestaurant()
    {
        var newRestaurant = new Restaurant
        {
            Name = "Test Restaurant",
            Cuisine = "Test Cuisine",
            Address = new Address 
            { 
                Street = "123 Test St", 
                City = "Test City", 
                State = "TS", 
                ZipCode = "12345" 
            },
            Location = new GeoLocation { Latitude = 37.0, Longitude = -122.0 },
            Rating = 0,
            IsOpen = true,
            OpenTime = TimeSpan.FromHours(9),
            CloseTime = TimeSpan.FromHours(21),
            DeliveryFee = 3.99,
            EstimatedDeliveryMinutes = 25
        };
        
        var created = await _restaurantService.CreateRestaurantAsync(newRestaurant);
        
        created.Should().NotBeNull();
        created.Id.Should().NotBeNullOrEmpty();
        created.Name.Should().Be("Test Restaurant");
        
        var allRestaurants = await _restaurantService.GetAllRestaurantsAsync();
        allRestaurants.Should().Contain(r => r.Id == created.Id);
    }
    
    [Fact]
    public async Task AddMenuItem_ShouldAddItemToRestaurantMenu()
    {
        var restaurants = await _restaurantService.GetAllRestaurantsAsync();
        var restaurant = restaurants.First();
        var initialMenuCount = restaurant.Menu.Count;
        
        var newItem = new MenuItem
        {
            Name = "Test Item",
            Description = "Test Description",
            Price = 9.99m,
            Category = "Test Category",
            IsAvailable = true,
            PreparationTimeMinutes = 10
        };
        
        var added = await _restaurantService.AddMenuItemAsync(restaurant.Id, newItem);
        
        added.Should().NotBeNull();
        added.Id.Should().NotBeNullOrEmpty();
        
        var menu = await _restaurantService.GetMenuAsync(restaurant.Id);
        menu.Should().HaveCount(initialMenuCount + 1);
        menu.Should().Contain(m => m.Name == "Test Item");
    }
    
    [Fact]
    public async Task UpdateMenuItem_ShouldModifyExistingItem()
    {
        var restaurants = await _restaurantService.GetAllRestaurantsAsync();
        var restaurant = restaurants.First();
        var menuItem = restaurant.Menu.First();
        
        var updatedItem = new MenuItem
        {
            Id = menuItem.Id,
            Name = "Updated Name",
            Description = "Updated Description",
            Price = 19.99m,
            Category = menuItem.Category,
            IsAvailable = false,
            PreparationTimeMinutes = 20
        };
        
        var success = await _restaurantService.UpdateMenuItemAsync(
            restaurant.Id, 
            menuItem.Id, 
            updatedItem);
        
        success.Should().BeTrue();
        
        var menu = await _restaurantService.GetMenuAsync(restaurant.Id);
        var updated = menu.First(m => m.Id == menuItem.Id);
        updated.Name.Should().Be("Updated Name");
        updated.Price.Should().Be(19.99m);
        updated.IsAvailable.Should().BeFalse();
    }
}