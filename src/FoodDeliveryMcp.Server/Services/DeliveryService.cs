using FoodDeliveryMcp.Server.Models.Common;
using FoodDeliveryMcp.Server.Models.Customers;
using FoodDeliveryMcp.Server.Models.Delivery;
using FoodDeliveryMcp.Server.Models.Orders;
using FoodDeliveryMcp.Server.Models.Restaurants;

namespace FoodDeliveryMcp.Server.Services;

public class DeliveryService
{
    private readonly DataStore _dataStore;
    private readonly Random _random = new();
    
    public DeliveryService(DataStore dataStore)
    {
        _dataStore = dataStore;
    }
    
    public async Task<List<DeliveryDriver>> GetAvailableDriversAsync()
    {
        return await Task.FromResult(_dataStore.Drivers
            .Where(d => d.Status == DriverStatus.Available)
            .ToList());
    }
    
    public async Task<DeliveryDriver?> GetDriverByIdAsync(string driverId)
    {
        return await Task.FromResult(_dataStore.Drivers.FirstOrDefault(d => d.Id == driverId));
    }
    
    public async Task<DeliveryDriver?> FindOptimalDriverAsync(Order order)
    {
        var restaurant = _dataStore.Restaurants.FirstOrDefault(r => r.Id == order.RestaurantId);
        if (restaurant == null) return null;
        
        var availableDrivers = await GetAvailableDriversAsync();
        if (!availableDrivers.Any()) return null;
        
        var optimalDriver = availableDrivers
            .OrderBy(d => restaurant.Location.DistanceTo(d.CurrentLocation))
            .ThenByDescending(d => d.Rating)
            .ThenBy(d => d.CurrentOrderIds.Count)
            .FirstOrDefault();
        
        return optimalDriver;
    }
    
    public async Task<(double Distance, int EstimatedMinutes, List<GeoLocation> Route)> CalculateDeliveryRouteAsync(
        string orderId)
    {
        var order = _dataStore.Orders.FirstOrDefault(o => o.Id == orderId);
        if (order == null) throw new InvalidOperationException($"Order {orderId} not found");
        
        var restaurant = _dataStore.Restaurants.FirstOrDefault(r => r.Id == order.RestaurantId);
        if (restaurant == null) throw new InvalidOperationException($"Restaurant not found");
        
        var driver = order.DriverId != null 
            ? _dataStore.Drivers.FirstOrDefault(d => d.Id == order.DriverId)
            : null;
        
        var startLocation = driver?.CurrentLocation ?? restaurant.Location;
        var deliveryLocation = new GeoLocation 
        { 
            Latitude = restaurant.Location.Latitude + (_random.NextDouble() - 0.5) * 0.05,
            Longitude = restaurant.Location.Longitude + (_random.NextDouble() - 0.5) * 0.05
        };
        
        var distance = startLocation.DistanceTo(restaurant.Location) + 
                      restaurant.Location.DistanceTo(deliveryLocation);
        
        var estimatedMinutes = (int)(distance * 3 + 10);
        
        var route = GenerateRoute(startLocation, restaurant.Location, deliveryLocation);
        
        return await Task.FromResult((distance, estimatedMinutes, route));
    }
    
    public async Task<bool> UpdateDriverLocationAsync(string driverId, double latitude, double longitude)
    {
        var driver = _dataStore.Drivers.FirstOrDefault(d => d.Id == driverId);
        if (driver == null) return false;
        
        driver.CurrentLocation = new GeoLocation { Latitude = latitude, Longitude = longitude };
        driver.LastActiveTime = DateTime.UtcNow;
        
        return await Task.FromResult(true);
    }
    
    public async Task<bool> UpdateDriverStatusAsync(string driverId, DriverStatus status)
    {
        var driver = _dataStore.Drivers.FirstOrDefault(d => d.Id == driverId);
        if (driver == null) return false;
        
        driver.Status = status;
        driver.LastActiveTime = DateTime.UtcNow;
        
        if (status == DriverStatus.Available)
        {
            driver.CurrentOrderIds.Clear();
        }
        
        return await Task.FromResult(true);
    }
    
    public async Task<bool> CompleteDeliveryAsync(string orderId, string driverId)
    {
        var order = _dataStore.Orders.FirstOrDefault(o => o.Id == orderId);
        var driver = _dataStore.Drivers.FirstOrDefault(d => d.Id == driverId);
        
        if (order == null || driver == null) return false;
        
        order.Status = OrderStatus.Delivered;
        order.ActualDeliveryTime = DateTime.UtcNow;
        
        driver.CurrentOrderIds.Remove(orderId);
        driver.CompletedDeliveries++;
        driver.Stats.TotalDeliveries++;
        driver.Stats.DeliveriesToday++;
        
        if (!driver.CurrentOrderIds.Any())
        {
            driver.Status = DriverStatus.Available;
        }
        
        var deliveryTime = (order.ActualDeliveryTime.Value - order.OrderedAt).TotalMinutes;
        driver.Stats.AverageDeliveryTimeMinutes = 
            (driver.Stats.AverageDeliveryTimeMinutes * (driver.Stats.TotalDeliveries - 1) + deliveryTime) 
            / driver.Stats.TotalDeliveries;
        
        driver.Stats.EarningsToday += CalculateDriverEarnings(order);
        
        return await Task.FromResult(true);
    }
    
    public async Task<List<Order>> GetActiveDeliveriesAsync(string driverId)
    {
        var driver = _dataStore.Drivers.FirstOrDefault(d => d.Id == driverId);
        if (driver == null) return new List<Order>();
        
        var activeOrders = _dataStore.Orders
            .Where(o => driver.CurrentOrderIds.Contains(o.Id))
            .ToList();
        
        return await Task.FromResult(activeOrders);
    }
    
    public async Task<(List<Order> OptimizedRoute, double TotalDistance, int EstimatedMinutes)> 
        OptimizeBatchDeliveryAsync(string driverId, List<string> orderIds)
    {
        var driver = _dataStore.Drivers.FirstOrDefault(d => d.Id == driverId);
        if (driver == null) throw new InvalidOperationException($"Driver {driverId} not found");
        
        var orders = _dataStore.Orders.Where(o => orderIds.Contains(o.Id)).ToList();
        if (orders.Count != orderIds.Count)
        {
            throw new InvalidOperationException("Some orders not found");
        }
        
        var optimizedRoute = OptimizeRouteUsingNearestNeighbor(driver.CurrentLocation, orders);
        
        var totalDistance = CalculateTotalDistance(driver.CurrentLocation, optimizedRoute);
        var estimatedMinutes = (int)(totalDistance * 3 + (orders.Count * 5));
        
        return await Task.FromResult((optimizedRoute, totalDistance, estimatedMinutes));
    }
    
    private List<Order> OptimizeRouteUsingNearestNeighbor(GeoLocation startLocation, List<Order> orders)
    {
        var optimizedRoute = new List<Order>();
        var remainingOrders = new List<Order>(orders);
        var currentLocation = startLocation;
        
        while (remainingOrders.Any())
        {
            var nearestOrder = remainingOrders
                .OrderBy(o =>
                {
                    var restaurant = _dataStore.Restaurants.FirstOrDefault(r => r.Id == o.RestaurantId);
                    return restaurant?.Location.DistanceTo(currentLocation) ?? double.MaxValue;
                })
                .First();
            
            optimizedRoute.Add(nearestOrder);
            remainingOrders.Remove(nearestOrder);
            
            var nextRestaurant = _dataStore.Restaurants.FirstOrDefault(r => r.Id == nearestOrder.RestaurantId);
            if (nextRestaurant != null)
            {
                currentLocation = nextRestaurant.Location;
            }
        }
        
        return optimizedRoute;
    }
    
    private double CalculateTotalDistance(GeoLocation startLocation, List<Order> route)
    {
        var totalDistance = 0.0;
        var currentLocation = startLocation;
        
        foreach (var order in route)
        {
            var restaurant = _dataStore.Restaurants.FirstOrDefault(r => r.Id == order.RestaurantId);
            if (restaurant != null)
            {
                totalDistance += currentLocation.DistanceTo(restaurant.Location);
                currentLocation = restaurant.Location;
            }
        }
        
        return totalDistance;
    }
    
    private List<GeoLocation> GenerateRoute(GeoLocation start, GeoLocation restaurant, GeoLocation delivery)
    {
        var route = new List<GeoLocation> { start };
        
        var steps = 5;
        for (int i = 1; i <= steps; i++)
        {
            var t = (double)i / steps;
            route.Add(new GeoLocation
            {
                Latitude = start.Latitude + (restaurant.Latitude - start.Latitude) * t,
                Longitude = start.Longitude + (restaurant.Longitude - start.Longitude) * t
            });
        }
        
        route.Add(restaurant);
        
        for (int i = 1; i <= steps; i++)
        {
            var t = (double)i / steps;
            route.Add(new GeoLocation
            {
                Latitude = restaurant.Latitude + (delivery.Latitude - restaurant.Latitude) * t,
                Longitude = restaurant.Longitude + (delivery.Longitude - restaurant.Longitude) * t
            });
        }
        
        route.Add(delivery);
        return route;
    }
    
    private decimal CalculateDriverEarnings(Order order)
    {
        var basePay = 3.00m;
        var distancePay = 1.50m;
        var tipShare = order.Tip * 0.8m;
        
        return basePay + distancePay + tipShare;
    }
}