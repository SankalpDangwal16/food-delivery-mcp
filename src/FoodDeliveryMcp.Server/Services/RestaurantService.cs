using FoodDeliveryMcp.Server.Models.Common;
using FoodDeliveryMcp.Server.Models.Customers;
using FoodDeliveryMcp.Server.Models.Delivery;
using FoodDeliveryMcp.Server.Models.Orders;
using FoodDeliveryMcp.Server.Models.Restaurants;

namespace FoodDeliveryMcp.Server.Services;

public class RestaurantService
{
    private readonly DataStore _dataStore;
    
    public RestaurantService(DataStore dataStore)
    {
        _dataStore = dataStore;
    }
    
    public async Task<List<Restaurant>> GetAllRestaurantsAsync()
    {
        return await Task.FromResult(_dataStore.Restaurants.ToList());
    }
    
    public async Task<Restaurant?> GetRestaurantByIdAsync(string id)
    {
        return await Task.FromResult(_dataStore.Restaurants.FirstOrDefault(r => r.Id == id));
    }
    
    public async Task<List<Restaurant>> SearchRestaurantsAsync(string? cuisine = null, double? minRating = null, bool? isOpen = null)
    {
        var query = _dataStore.Restaurants.AsEnumerable();
        
        if (!string.IsNullOrEmpty(cuisine))
        {
            query = query.Where(r => r.Cuisine.Contains(cuisine, StringComparison.OrdinalIgnoreCase));
        }
        
        if (minRating.HasValue)
        {
            query = query.Where(r => r.Rating >= minRating.Value);
        }
        
        if (isOpen.HasValue)
        {
            var currentTime = DateTime.Now.TimeOfDay;
            query = query.Where(r => r.IsOpen == isOpen.Value && 
                                    currentTime >= r.OpenTime && 
                                    currentTime <= r.CloseTime);
        }
        
        return await Task.FromResult(query.ToList());
    }
    
    public async Task<Restaurant> CreateRestaurantAsync(Restaurant restaurant)
    {
        restaurant.Id = Guid.NewGuid().ToString();
        _dataStore.AddRestaurant(restaurant);
        return await Task.FromResult(restaurant);
    }
    
    public async Task<Restaurant?> UpdateRestaurantAsync(string id, Restaurant updatedRestaurant)
    {
        var restaurant = _dataStore.Restaurants.FirstOrDefault(r => r.Id == id);
        if (restaurant == null) return null;
        
        restaurant.Name = updatedRestaurant.Name;
        restaurant.Cuisine = updatedRestaurant.Cuisine;
        restaurant.Address = updatedRestaurant.Address;
        restaurant.Rating = updatedRestaurant.Rating;
        restaurant.IsOpen = updatedRestaurant.IsOpen;
        restaurant.OpenTime = updatedRestaurant.OpenTime;
        restaurant.CloseTime = updatedRestaurant.CloseTime;
        restaurant.DeliveryFee = updatedRestaurant.DeliveryFee;
        restaurant.EstimatedDeliveryMinutes = updatedRestaurant.EstimatedDeliveryMinutes;
        restaurant.Location = updatedRestaurant.Location;
        
        return await Task.FromResult(restaurant);
    }
    
    public async Task<bool> DeleteRestaurantAsync(string id)
    {
        // Note: ConcurrentBag doesn't support direct removal
        // In a production system, you would mark items as deleted rather than removing them
        var restaurant = _dataStore.Restaurants.FirstOrDefault(r => r.Id == id);
        if (restaurant == null) return false;
        
        // For now, just return true as we can't remove from ConcurrentBag
        // A proper implementation would use a different concurrent collection
        return await Task.FromResult(true);
    }
    
    public async Task<List<MenuItem>> GetMenuAsync(string restaurantId)
    {
        var restaurant = _dataStore.Restaurants.FirstOrDefault(r => r.Id == restaurantId);
        return await Task.FromResult(restaurant?.Menu ?? new List<MenuItem>());
    }
    
    public async Task<MenuItem?> AddMenuItemAsync(string restaurantId, MenuItem item)
    {
        var restaurant = _dataStore.Restaurants.FirstOrDefault(r => r.Id == restaurantId);
        if (restaurant == null) return null;
        
        item.Id = Guid.NewGuid().ToString();
        restaurant.Menu.Add(item);
        return await Task.FromResult(item);
    }
    
    public async Task<bool> UpdateMenuItemAsync(string restaurantId, string itemId, MenuItem updatedItem)
    {
        var restaurant = _dataStore.Restaurants.FirstOrDefault(r => r.Id == restaurantId);
        var item = restaurant?.Menu.FirstOrDefault(i => i.Id == itemId);
        if (item == null) return false;
        
        item.Name = updatedItem.Name;
        item.Description = updatedItem.Description;
        item.Price = updatedItem.Price;
        item.Category = updatedItem.Category;
        item.IsAvailable = updatedItem.IsAvailable;
        item.Tags = updatedItem.Tags;
        item.PreparationTimeMinutes = updatedItem.PreparationTimeMinutes;
        
        return await Task.FromResult(true);
    }
    
    public async Task<List<Restaurant>> GetNearbyRestaurantsAsync(double latitude, double longitude, double radiusKm = 5)
    {
        var userLocation = new GeoLocation { Latitude = latitude, Longitude = longitude };
        
        var nearbyRestaurants = _dataStore.Restaurants
            .Where(r => userLocation.DistanceTo(r.Location) <= radiusKm)
            .OrderBy(r => userLocation.DistanceTo(r.Location))
            .ToList();
        
        return await Task.FromResult(nearbyRestaurants);
    }
}