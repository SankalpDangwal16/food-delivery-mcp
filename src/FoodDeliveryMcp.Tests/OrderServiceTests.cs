using Xunit;
using FluentAssertions;
using FoodDeliveryMcp.Server.Services;
using FoodDeliveryMcp.Server.Models;

namespace FoodDeliveryMcp.Tests;

public class OrderServiceTests
{
    private readonly OrderService _orderService;
    private readonly RestaurantService _restaurantService;
    private readonly DataStore _dataStore;
    
    public OrderServiceTests()
    {
        _dataStore = new DataStore();
        _restaurantService = new RestaurantService(_dataStore);
        _orderService = new OrderService(_dataStore, _restaurantService);
    }
    
    [Fact]
    public async Task CreateOrder_WithValidData_ShouldCreateSuccessfully()
    {
        var customer = _dataStore.Customers.First();
        var restaurant = _dataStore.Restaurants.First();
        var menuItem = restaurant.Menu.First();
        
        var orderItems = new List<OrderItem>
        {
            new OrderItem
            {
                MenuItemId = menuItem.Id,
                Quantity = 2
            }
        };
        
        var deliveryAddress = new Address
        {
            Street = "123 Test St",
            City = "San Francisco",
            State = "CA",
            ZipCode = "94102"
        };
        
        var order = await _orderService.CreateOrderAsync(
            customer.Id,
            restaurant.Id,
            orderItems,
            deliveryAddress);
        
        order.Should().NotBeNull();
        order.Id.Should().NotBeNullOrEmpty();
        order.Status.Should().Be(OrderStatus.Pending);
        order.Items.Should().HaveCount(1);
        order.Total.Should().BeGreaterThan(0);
    }
    
    [Fact]
    public async Task CreateOrder_WithInvalidRestaurant_ShouldThrow()
    {
        var customer = _dataStore.Customers.First();
        var orderItems = new List<OrderItem>
        {
            new OrderItem { MenuItemId = "item-1", Quantity = 1 }
        };
        var deliveryAddress = new Address();
        
        var act = async () => await _orderService.CreateOrderAsync(
            customer.Id,
            "invalid-restaurant-id",
            orderItems,
            deliveryAddress);
        
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*Restaurant*not found*");
    }
    
    [Fact]
    public async Task UpdateOrderStatus_WithValidTransition_ShouldUpdate()
    {
        var customer = _dataStore.Customers.First();
        var restaurant = _dataStore.Restaurants.First();
        var menuItem = restaurant.Menu.First();
        
        var orderItems = new List<OrderItem>
        {
            new OrderItem { MenuItemId = menuItem.Id, Quantity = 1 }
        };
        
        var order = await _orderService.CreateOrderAsync(
            customer.Id,
            restaurant.Id,
            orderItems,
            new Address());
        
        var updated = await _orderService.UpdateOrderStatusAsync(
            order.Id,
            OrderStatus.Confirmed);
        
        updated.Should().NotBeNull();
        updated.Status.Should().Be(OrderStatus.Confirmed);
        updated.Events.Should().HaveCountGreaterThan(1);
    }
    
    [Fact]
    public async Task UpdateOrderStatus_WithInvalidTransition_ShouldThrow()
    {
        var customer = _dataStore.Customers.First();
        var restaurant = _dataStore.Restaurants.First();
        var menuItem = restaurant.Menu.First();
        
        var orderItems = new List<OrderItem>
        {
            new OrderItem { MenuItemId = menuItem.Id, Quantity = 1 }
        };
        
        var order = await _orderService.CreateOrderAsync(
            customer.Id,
            restaurant.Id,
            orderItems,
            new Address());
        
        var act = async () => await _orderService.UpdateOrderStatusAsync(
            order.Id,
            OrderStatus.Delivered);
        
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*Invalid status transition*");
    }
    
    [Fact]
    public async Task CancelOrder_WhenNotDelivered_ShouldSucceed()
    {
        var customer = _dataStore.Customers.First();
        var restaurant = _dataStore.Restaurants.First();
        var menuItem = restaurant.Menu.First();
        
        var orderItems = new List<OrderItem>
        {
            new OrderItem { MenuItemId = menuItem.Id, Quantity = 1 }
        };
        
        var order = await _orderService.CreateOrderAsync(
            customer.Id,
            restaurant.Id,
            orderItems,
            new Address());
        
        var success = await _orderService.CancelOrderAsync(order.Id, "Customer request");
        
        success.Should().BeTrue();
        
        var cancelledOrder = await _orderService.GetOrderByIdAsync(order.Id);
        cancelledOrder.Status.Should().Be(OrderStatus.Cancelled);
    }
    
    [Fact]
    public async Task AssignDriver_ToOrder_ShouldUpdateBoth()
    {
        var customer = _dataStore.Customers.First();
        var restaurant = _dataStore.Restaurants.First();
        var menuItem = restaurant.Menu.First();
        var driver = _dataStore.Drivers.First(d => d.Status == DriverStatus.Available);
        
        var orderItems = new List<OrderItem>
        {
            new OrderItem { MenuItemId = menuItem.Id, Quantity = 1 }
        };
        
        var order = await _orderService.CreateOrderAsync(
            customer.Id,
            restaurant.Id,
            orderItems,
            new Address());
        
        var assignedOrder = await _orderService.AssignDriverAsync(order.Id, driver.Id);
        
        assignedOrder.Should().NotBeNull();
        assignedOrder.DriverId.Should().Be(driver.Id);
        
        driver.Status.Should().Be(DriverStatus.Busy);
        driver.CurrentOrderIds.Should().Contain(order.Id);
    }
    
    [Fact]
    public async Task GetOrdersByCustomer_ShouldReturnCustomerOrders()
    {
        var customer = _dataStore.Customers.First();
        
        var orders = await _orderService.GetOrdersByCustomerAsync(customer.Id);
        
        orders.Should().NotBeNull();
        orders.Should().OnlyContain(o => o.CustomerId == customer.Id);
        orders.Should().BeInDescendingOrder(o => o.OrderedAt);
    }
}