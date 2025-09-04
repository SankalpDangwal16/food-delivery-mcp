using FoodDeliveryMcp.Server.Models.Common;
using FoodDeliveryMcp.Server.Models.Customers;
using FoodDeliveryMcp.Server.Models.Delivery;
using FoodDeliveryMcp.Server.Models.Orders;
using FoodDeliveryMcp.Server.Models.Restaurants;

namespace FoodDeliveryMcp.Server.Services;

public class OrderService
{
    private readonly DataStore _dataStore;
    private readonly RestaurantService _restaurantService;
    
    public OrderService(DataStore dataStore, RestaurantService restaurantService)
    {
        _dataStore = dataStore;
        _restaurantService = restaurantService;
    }
    
    public async Task<Order?> CreateOrderAsync(string customerId, string restaurantId, List<OrderItem> items, Address deliveryAddress)
    {
        var restaurant = await _restaurantService.GetRestaurantByIdAsync(restaurantId);
        if (restaurant == null)
        {
            throw new InvalidOperationException($"Restaurant {restaurantId} not found");
        }
        
        var customer = _dataStore.Customers.FirstOrDefault(c => c.Id == customerId);
        if (customer == null)
        {
            throw new InvalidOperationException($"Customer {customerId} not found");
        }
        
        var validationResult = await ValidateOrderItemsAsync(restaurantId, items);
        if (!validationResult.IsValid)
        {
            throw new InvalidOperationException($"Order validation failed: {validationResult.ErrorMessage}");
        }
        
        var order = new Order
        {
            Id = Guid.NewGuid().ToString(),
            CustomerId = customerId,
            RestaurantId = restaurantId,
            Items = items,
            Status = OrderStatus.Pending,
            OrderedAt = DateTime.UtcNow,
            DeliveryAddress = deliveryAddress,
            DeliveryFee = (decimal)restaurant.DeliveryFee
        };
        
        CalculateOrderTotals(order);
        
        order.EstimatedDeliveryTime = CalculateEstimatedDeliveryTime(restaurant, items);
        
        order.Events.Add(new OrderEvent
        {
            Timestamp = DateTime.UtcNow,
            Status = OrderStatus.Pending,
            Description = "Order placed"
        });
        
        // Use thread-safe method to add order
        _dataStore.AddOrder(order);
        
        if (customer != null)
        {
            // Thread-safe update of customer
            customer.OrderHistory.Add(order.Id);
            customer.LastOrderAt = DateTime.UtcNow;
        }
        
        return await Task.FromResult(order);
    }
    
    public async Task<Order?> GetOrderByIdAsync(string orderId)
    {
        return await Task.FromResult(_dataStore.Orders.FirstOrDefault(o => o.Id == orderId));
    }
    
    public async Task<List<Order>> GetOrdersByCustomerAsync(string customerId)
    {
        return await Task.FromResult(_dataStore.Orders
            .Where(o => o.CustomerId == customerId)
            .OrderByDescending(o => o.OrderedAt)
            .ToList());
    }
    
    public async Task<List<Order>> GetOrdersByRestaurantAsync(string restaurantId)
    {
        return await Task.FromResult(_dataStore.Orders
            .Where(o => o.RestaurantId == restaurantId)
            .OrderByDescending(o => o.OrderedAt)
            .ToList());
    }
    
    public async Task<Order?> UpdateOrderStatusAsync(string orderId, OrderStatus newStatus, string? description = null)
    {
        var order = _dataStore.Orders.FirstOrDefault(o => o.Id == orderId);
        if (order == null) return null;
        
        if (!IsValidStatusTransition(order.Status, newStatus))
        {
            throw new InvalidOperationException($"Invalid status transition from {order.Status} to {newStatus}");
        }
        
        order.Status = newStatus;
        order.Events.Add(new OrderEvent
        {
            Timestamp = DateTime.UtcNow,
            Status = newStatus,
            Description = description ?? $"Order status changed to {newStatus}"
        });
        
        if (newStatus == OrderStatus.Delivered)
        {
            order.ActualDeliveryTime = DateTime.UtcNow;
            UpdateCustomerLoyaltyPoints(order);
        }
        
        return await Task.FromResult(order);
    }
    
    public async Task<bool> CancelOrderAsync(string orderId, string reason)
    {
        var order = _dataStore.Orders.FirstOrDefault(o => o.Id == orderId);
        if (order == null) return false;
        
        if (order.Status == OrderStatus.Delivered || order.Status == OrderStatus.OutForDelivery)
        {
            return false;
        }
        
        order.Status = OrderStatus.Cancelled;
        order.Events.Add(new OrderEvent
        {
            Timestamp = DateTime.UtcNow,
            Status = OrderStatus.Cancelled,
            Description = $"Order cancelled: {reason}"
        });
        
        return await Task.FromResult(true);
    }
    
    public async Task<Order?> AssignDriverAsync(string orderId, string driverId)
    {
        var order = _dataStore.Orders.FirstOrDefault(o => o.Id == orderId);
        var driver = _dataStore.Drivers.FirstOrDefault(d => d.Id == driverId);
        
        if (order == null || driver == null) return null;
        
        if (driver.Status != DriverStatus.Available)
        {
            throw new InvalidOperationException($"Driver {driverId} is not available");
        }
        
        order.DriverId = driverId;
        driver.Status = DriverStatus.Busy;
        driver.CurrentOrderIds.Add(orderId);
        
        order.Events.Add(new OrderEvent
        {
            Timestamp = DateTime.UtcNow,
            Status = order.Status,
            Description = $"Driver {driver.Name} assigned"
        });
        
        return await Task.FromResult(order);
    }
    
    private async Task<(bool IsValid, string ErrorMessage)> ValidateOrderItemsAsync(string restaurantId, List<OrderItem> items)
    {
        var menu = await _restaurantService.GetMenuAsync(restaurantId);
        
        foreach (var item in items)
        {
            var menuItem = menu.FirstOrDefault(m => m.Id == item.MenuItemId);
            if (menuItem == null)
            {
                return (false, $"Menu item {item.MenuItemId} not found");
            }
            
            if (!menuItem.IsAvailable)
            {
                return (false, $"Menu item {menuItem.Name} is not available");
            }
            
            if (item.Quantity <= 0)
            {
                return (false, $"Invalid quantity for {menuItem.Name}");
            }
            
            item.Name = menuItem.Name;
            item.UnitPrice = menuItem.Price;
        }
        
        return (true, string.Empty);
    }
    
    private void CalculateOrderTotals(Order order)
    {
        order.SubTotal = order.Items.Sum(i => i.TotalPrice);
        order.Tax = Math.Round(order.SubTotal * 0.0875m, 2);
        order.Tip = Math.Round(order.SubTotal * 0.15m, 2);
        order.Total = order.SubTotal + order.Tax + order.DeliveryFee + order.Tip;
    }
    
    private DateTime CalculateEstimatedDeliveryTime(Restaurant restaurant, List<OrderItem> items)
    {
        var maxPrepTime = items
            .Select(i => _dataStore.Restaurants
                .SelectMany(r => r.Menu)
                .FirstOrDefault(m => m.Id == i.MenuItemId)?.PreparationTimeMinutes ?? 15)
            .Max();
        
        var totalMinutes = maxPrepTime + restaurant.EstimatedDeliveryMinutes;
        return DateTime.UtcNow.AddMinutes(totalMinutes);
    }
    
    private bool IsValidStatusTransition(OrderStatus current, OrderStatus next)
    {
        return (current, next) switch
        {
            (OrderStatus.Pending, OrderStatus.Confirmed) => true,
            (OrderStatus.Confirmed, OrderStatus.Preparing) => true,
            (OrderStatus.Preparing, OrderStatus.ReadyForPickup) => true,
            (OrderStatus.ReadyForPickup, OrderStatus.OutForDelivery) => true,
            (OrderStatus.OutForDelivery, OrderStatus.Delivered) => true,
            (_, OrderStatus.Cancelled) when current != OrderStatus.Delivered => true,
            _ => false
        };
    }
    
    private void UpdateCustomerLoyaltyPoints(Order order)
    {
        var customer = _dataStore.Customers.FirstOrDefault(c => c.Id == order.CustomerId);
        if (customer != null)
        {
            var pointsEarned = (int)(order.Total * 10);
            customer.Loyalty.Points += pointsEarned;
            customer.Loyalty.OrdersThisMonth++;
            customer.Loyalty.SpentThisMonth += order.Total;
            
            if (customer.Loyalty.Points > 1000 && customer.Loyalty.Tier == "Bronze")
            {
                customer.Loyalty.Tier = "Silver";
            }
            else if (customer.Loyalty.Points > 5000 && customer.Loyalty.Tier == "Silver")
            {
                customer.Loyalty.Tier = "Gold";
            }
        }
    }
}