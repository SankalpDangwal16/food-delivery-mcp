using System.Text.Json;
using FoodDeliveryMcp.Server.Services;
using FoodDeliveryMcp.Server.Models.Common;
using FoodDeliveryMcp.Server.Models.Customers;
using FoodDeliveryMcp.Server.Models.Delivery;
using FoodDeliveryMcp.Server.Models.Orders;
using FoodDeliveryMcp.Server.Models.Restaurants;

namespace FoodDeliveryMcp.Server.Mcp;

public class ResourcesManager
{
    private readonly RestaurantService _restaurantService;
    private readonly OrderService _orderService;
    private readonly DeliveryService _deliveryService;
    private readonly DataStore _dataStore;

    public ResourcesManager(
        RestaurantService restaurantService,
        OrderService orderService,
        DeliveryService deliveryService,
        DataStore dataStore)
    {
        _restaurantService = restaurantService;
        _orderService = orderService;
        _deliveryService = deliveryService;
        _dataStore = dataStore;
    }

    public object GetResourcesList()
    {
        return new
        {
            resources = new[]
            {
                new
                {
                    uri = "menu://popular",
                    name = "Popular Menu Items",
                    description = "Most ordered menu items across all restaurants",
                    mimeType = "application/json"
                },
                new
                {
                    uri = "analytics://restaurant-performance",
                    name = "Restaurant Performance Metrics",
                    description = "Performance analytics for all restaurants",
                    mimeType = "application/json"
                },
                new
                {
                    uri = "analytics://driver-stats",
                    name = "Driver Statistics",
                    description = "Comprehensive driver performance statistics",
                    mimeType = "application/json"
                },
                new
                {
                    uri = "data://active-orders",
                    name = "Active Orders",
                    description = "All currently active orders in the system",
                    mimeType = "application/json"
                },
                new
                {
                    uri = "data://customer-insights",
                    name = "Customer Insights",
                    description = "Customer behavior and preference data",
                    mimeType = "application/json"
                }
            }
        };
    }

    public async Task<object> ReadResourceAsync(string uri)
    {
        var content = uri switch
        {
            "menu://popular" => await GetPopularMenuItems(),
            "analytics://restaurant-performance" => await GetRestaurantPerformance(),
            "analytics://driver-stats" => await GetDriverStatistics(),
            "data://active-orders" => await GetActiveOrders(),
            "data://customer-insights" => await GetCustomerInsights(),
            _ => throw new ArgumentException($"Unknown resource URI: {uri}")
        };

        return new
        {
            contents = new[]
            {
                new
                {
                    uri = uri,
                    mimeType = "application/json",
                    text = JsonSerializer.Serialize(content, new JsonSerializerOptions { WriteIndented = true })
                }
            }
        };
    }

    private async Task<object> GetPopularMenuItems()
    {
        var allMenuItems = new List<dynamic>();
        
        foreach (var restaurant in _dataStore.Restaurants)
        {
            foreach (var item in restaurant.Menu)
            {
                allMenuItems.Add(new
                {
                    restaurantId = restaurant.Id,
                    restaurantName = restaurant.Name,
                    itemId = item.Id,
                    itemName = item.Name,
                    price = item.Price,
                    category = item.Category,
                    orderCount = Random.Shared.Next(50, 500), // Simulated order count
                    rating = Math.Round(3.5 + Random.Shared.NextDouble() * 1.5, 1)
                });
            }
        }
        
        var popularItems = allMenuItems
            .OrderByDescending(x => x.orderCount)
            .Take(10)
            .ToList();
        
        return await Task.FromResult(new
        {
            lastUpdated = DateTime.UtcNow,
            timeRange = "Last 30 days",
            popularItems
        });
    }

    private async Task<object> GetRestaurantPerformance()
    {
        var metrics = _dataStore.Restaurants.Select(r => new
        {
            restaurantId = r.Id,
            restaurantName = r.Name,
            rating = r.Rating,
            totalOrders = _dataStore.Orders.Count(o => o.RestaurantId == r.Id),
            averageOrderValue = _dataStore.Orders
                .Where(o => o.RestaurantId == r.Id)
                .Select(o => o.Total)
                .DefaultIfEmpty(0)
                .Average(),
            averageDeliveryTime = r.EstimatedDeliveryMinutes,
            isCurrentlyOpen = r.IsOpen && 
                DateTime.Now.TimeOfDay >= r.OpenTime && 
                DateTime.Now.TimeOfDay <= r.CloseTime
        }).ToList();
        
        return await Task.FromResult(new
        {
            lastUpdated = DateTime.UtcNow,
            totalRestaurants = metrics.Count,
            averageRating = metrics.Average(m => m.rating),
            metrics
        });
    }

    private async Task<object> GetDriverStatistics()
    {
        var driverStats = _dataStore.Drivers.Select(d => new
        {
            driverId = d.Id,
            driverName = d.Name,
            status = d.Status.ToString(),
            rating = d.Rating,
            completedDeliveries = d.CompletedDeliveries,
            currentLocation = d.CurrentLocation,
            vehicleType = d.VehicleType,
            stats = d.Stats ?? new DriverStats
            {
                AverageDeliveryTimeMinutes = 25,
                AverageRating = d.Rating,
                TotalDeliveries = d.CompletedDeliveries,
                DeliveriesToday = Random.Shared.Next(5, 15),
                EarningsToday = Random.Shared.Next(80, 200),
                AcceptanceRate = 0.85 + Random.Shared.NextDouble() * 0.15
            }
        }).ToList();
        
        return await Task.FromResult(new
        {
            lastUpdated = DateTime.UtcNow,
            totalDrivers = driverStats.Count,
            availableDrivers = driverStats.Count(d => d.status == "Available"),
            busyDrivers = driverStats.Count(d => d.status == "Busy"),
            offlineDrivers = driverStats.Count(d => d.status == "Offline"),
            averageRating = driverStats.Average(d => d.rating),
            drivers = driverStats
        });
    }

    private async Task<object> GetActiveOrders()
    {
        var activeOrders = _dataStore.Orders
            .Where(o => o.Status != OrderStatus.Delivered && o.Status != OrderStatus.Cancelled)
            .Select(o => new
            {
                orderId = o.Id,
                customerId = o.CustomerId,
                restaurantId = o.RestaurantId,
                status = o.Status.ToString(),
                total = o.Total,
                orderedAt = o.OrderedAt,
                estimatedDeliveryTime = o.EstimatedDeliveryTime,
                driverId = o.DriverId,
                items = o.Items.Select(i => new
                {
                    menuItemId = i.MenuItemId,
                    quantity = i.Quantity,
                    unitPrice = i.UnitPrice,
                    totalPrice = i.TotalPrice
                })
            })
            .ToList();
        
        return await Task.FromResult(new
        {
            lastUpdated = DateTime.UtcNow,
            totalActiveOrders = activeOrders.Count,
            ordersByStatus = activeOrders.GroupBy(o => o.status)
                .ToDictionary(g => g.Key, g => g.Count()),
            orders = activeOrders
        });
    }

    private async Task<object> GetCustomerInsights()
    {
        var customers = _dataStore.Customers.Select(c => new
        {
            customerId = c.Id,
            name = c.Name,
            registeredAt = c.RegisteredAt,
            totalOrders = _dataStore.Orders.Count(o => o.CustomerId == c.Id),
            totalSpent = _dataStore.Orders
                .Where(o => o.CustomerId == c.Id)
                .Select(o => o.Total)
                .DefaultIfEmpty(0)
                .Sum(),
            favoriteRestaurants = _dataStore.Orders
                .Where(o => o.CustomerId == c.Id)
                .GroupBy(o => o.RestaurantId)
                .OrderByDescending(g => g.Count())
                .Take(3)
                .Select(g => _dataStore.Restaurants.FirstOrDefault(r => r.Id == g.Key)?.Name)
                .Where(name => name != null)
                .ToList(),
            loyalty = c.Loyalty
        }).ToList();
        
        return await Task.FromResult(new
        {
            lastUpdated = DateTime.UtcNow,
            totalCustomers = customers.Count,
            averageOrdersPerCustomer = customers.Average(c => c.totalOrders),
            averageSpentPerCustomer = customers.Average(c => c.totalSpent),
            customers
        });
    }
}