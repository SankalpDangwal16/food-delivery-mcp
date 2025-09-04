using System.ComponentModel;
using System.Text.Json;
using FoodDeliveryMcp.Server.Models.Common;
using FoodDeliveryMcp.Server.Models.Customers;
using FoodDeliveryMcp.Server.Models.Delivery;
using FoodDeliveryMcp.Server.Models.Orders;
using FoodDeliveryMcp.Server.Models.Restaurants;
using FoodDeliveryMcp.Server.Services;

namespace FoodDeliveryMcp.Server.Controllers;

public class DemoController
{
    private readonly RestaurantService _restaurantService;
    private readonly OrderService _orderService;
    private readonly DeliveryService _deliveryService;
    private readonly PricingService _pricingService;
    
    public DemoController(
        RestaurantService restaurantService,
        OrderService orderService,
        DeliveryService deliveryService,
        PricingService pricingService)
    {
        _restaurantService = restaurantService;
        _orderService = orderService;
        _deliveryService = deliveryService;
        _pricingService = pricingService;
    }
    
    public async Task RunDemoAsync()
    {
        Console.WriteLine("=== Food Delivery MCP Server Demo ===\n");
        
        // Restaurant Demo
        Console.WriteLine("1. Getting all restaurants...");
        var restaurants = await _restaurantService.GetAllRestaurantsAsync();
        Console.WriteLine($"Found {restaurants.Count} restaurants");
        
        // Search Demo
        Console.WriteLine("\n2. Searching for Italian restaurants...");
        var italianRestaurants = await _restaurantService.SearchRestaurantsAsync(cuisine: "Italian");
        foreach (var restaurant in italianRestaurants)
        {
            Console.WriteLine($"   - {restaurant.Name} (Rating: {restaurant.Rating})");
        }
        
        // Menu Demo
        Console.WriteLine("\n3. Getting menu for first restaurant...");
        var firstRestaurant = restaurants.First();
        var menu = await _restaurantService.GetMenuAsync(firstRestaurant.Id);
        Console.WriteLine($"   Menu for {firstRestaurant.Name}:");
        foreach (var item in menu.Take(3))
        {
            Console.WriteLine($"     - {item.Name}: ${item.Price} ({item.Category})");
        }
        
        // Order Demo
        Console.WriteLine("\n4. Creating a sample order...");
        var customer = await GetSampleCustomerAsync();
        var orderItems = new List<OrderItem>
        {
            new OrderItem
            {
                MenuItemId = menu.First().Id,
                Quantity = 2
            }
        };
        
        var deliveryAddress = new Address
        {
            Street = "100 Test St",
            City = "San Francisco",
            State = "CA",
            ZipCode = "94102"
        };
        
        try
        {
            var order = await _orderService.CreateOrderAsync(
                customer.Id,
                firstRestaurant.Id,
                orderItems,
                deliveryAddress);
            
            Console.WriteLine($"   Order created: {order.Id}");
            Console.WriteLine($"   Total: ${order.Total:F2}");
            Console.WriteLine($"   Status: {order.Status}");
            
            // Driver Assignment Demo
            Console.WriteLine("\n5. Finding optimal driver...");
            var optimalDriver = await _deliveryService.FindOptimalDriverAsync(order);
            if (optimalDriver != null)
            {
                Console.WriteLine($"   Best driver: {optimalDriver.Name} (Rating: {optimalDriver.Rating})");
                
                // Assign driver
                await _orderService.AssignDriverAsync(order.Id, optimalDriver.Id);
                Console.WriteLine($"   Driver assigned successfully");
            }
            
            // Pricing Demo
            Console.WriteLine("\n6. Testing dynamic pricing...");
            var surgeMultiplier = await _pricingService.CalculateSurgePriceAsync(firstRestaurant.Id, DateTime.UtcNow);
            Console.WriteLine($"   Current surge multiplier: {surgeMultiplier:F2}x");
            
            var deliveryFee = await _pricingService.CalculateDeliveryFeeAsync(5.0, DateTime.UtcNow);
            Console.WriteLine($"   Delivery fee (5km): ${deliveryFee:F2}");
            
        }
        catch (Exception ex)
        {
            Console.WriteLine($"   Error creating order: {ex.Message}");
        }
        
        Console.WriteLine("\n=== Demo completed ===");
        Console.WriteLine("This demonstrates the core food delivery platform functionality.");
        Console.WriteLine("MCP integration would expose these as tools/resources for AI interaction.");
    }
    
    private async Task<Customer> GetSampleCustomerAsync()
    {
        // For demo purposes, create a sample customer
        return new Customer
        {
            Id = "demo-customer-1",
            Name = "Demo Customer",
            Email = "demo@example.com",
            Phone = "555-0123",
            DefaultAddress = new Address
            {
                Street = "100 Test St",
                City = "San Francisco",
                State = "CA",
                ZipCode = "94102"
            }
        };
    }
}