using FoodDeliveryMcp.Server.Models;

namespace FoodDeliveryMcp.Server.Services;

public class DataStore
{
    private readonly List<Restaurant> _restaurants = new();
    private readonly List<Order> _orders = new();
    private readonly List<DeliveryDriver> _drivers = new();
    private readonly List<Customer> _customers = new();
    
    public DataStore()
    {
        InitializeData();
    }
    
    public List<Restaurant> Restaurants => _restaurants;
    public List<Order> Orders => _orders;
    public List<DeliveryDriver> Drivers => _drivers;
    public List<Customer> Customers => _customers;
    
    private void InitializeData()
    {
        _restaurants.AddRange(new[]
        {
            new Restaurant
            {
                Id = "rest-1",
                Name = "Pizza Palace",
                Cuisine = "Italian",
                Address = new Address 
                { 
                    Street = "123 Main St", 
                    City = "San Francisco", 
                    State = "CA", 
                    ZipCode = "94102" 
                },
                Rating = 4.5,
                IsOpen = true,
                OpenTime = TimeSpan.FromHours(11),
                CloseTime = TimeSpan.FromHours(22),
                DeliveryFee = 2.99,
                EstimatedDeliveryMinutes = 30,
                Location = new GeoLocation { Latitude = 37.7749, Longitude = -122.4194 },
                Menu = new List<MenuItem>
                {
                    new MenuItem
                    {
                        Id = "item-1",
                        Name = "Margherita Pizza",
                        Description = "Fresh tomatoes, mozzarella, basil",
                        Price = 14.99m,
                        Category = "Pizza",
                        PreparationTimeMinutes = 15,
                        Tags = new List<string> { "Vegetarian", "Popular" }
                    },
                    new MenuItem
                    {
                        Id = "item-2",
                        Name = "Pepperoni Pizza",
                        Description = "Classic pepperoni with mozzarella",
                        Price = 16.99m,
                        Category = "Pizza",
                        PreparationTimeMinutes = 15
                    },
                    new MenuItem
                    {
                        Id = "item-3",
                        Name = "Caesar Salad",
                        Description = "Romaine lettuce, parmesan, croutons",
                        Price = 9.99m,
                        Category = "Salads",
                        PreparationTimeMinutes = 5,
                        Tags = new List<string> { "Healthy" }
                    }
                }
            },
            new Restaurant
            {
                Id = "rest-2",
                Name = "Sushi Express",
                Cuisine = "Japanese",
                Address = new Address 
                { 
                    Street = "456 Market St", 
                    City = "San Francisco", 
                    State = "CA", 
                    ZipCode = "94103" 
                },
                Rating = 4.7,
                IsOpen = true,
                OpenTime = TimeSpan.FromHours(12),
                CloseTime = TimeSpan.FromHours(21),
                DeliveryFee = 3.99,
                EstimatedDeliveryMinutes = 25,
                Location = new GeoLocation { Latitude = 37.7849, Longitude = -122.4094 },
                Menu = new List<MenuItem>
                {
                    new MenuItem
                    {
                        Id = "item-4",
                        Name = "California Roll",
                        Description = "Crab, avocado, cucumber",
                        Price = 8.99m,
                        Category = "Rolls",
                        PreparationTimeMinutes = 10
                    },
                    new MenuItem
                    {
                        Id = "item-5",
                        Name = "Salmon Sashimi",
                        Description = "Fresh salmon slices (6 pieces)",
                        Price = 12.99m,
                        Category = "Sashimi",
                        PreparationTimeMinutes = 5,
                        Tags = new List<string> { "Gluten-Free" }
                    }
                }
            },
            new Restaurant
            {
                Id = "rest-3",
                Name = "Burger Barn",
                Cuisine = "American",
                Address = new Address 
                { 
                    Street = "789 Mission St", 
                    City = "San Francisco", 
                    State = "CA", 
                    ZipCode = "94105" 
                },
                Rating = 4.2,
                IsOpen = true,
                OpenTime = TimeSpan.FromHours(10),
                CloseTime = TimeSpan.FromHours(23),
                DeliveryFee = 2.49,
                EstimatedDeliveryMinutes = 20,
                Location = new GeoLocation { Latitude = 37.7849, Longitude = -122.3994 },
                Menu = new List<MenuItem>
                {
                    new MenuItem
                    {
                        Id = "item-6",
                        Name = "Classic Burger",
                        Description = "Beef patty, lettuce, tomato, onion",
                        Price = 10.99m,
                        Category = "Burgers",
                        PreparationTimeMinutes = 12
                    },
                    new MenuItem
                    {
                        Id = "item-7",
                        Name = "French Fries",
                        Description = "Crispy golden fries",
                        Price = 4.99m,
                        Category = "Sides",
                        PreparationTimeMinutes = 5
                    }
                }
            }
        });
        
        _drivers.AddRange(new[]
        {
            new DeliveryDriver
            {
                Id = "driver-1",
                Name = "John Smith",
                Phone = "555-0101",
                VehicleType = "Car",
                LicensePlate = "ABC123",
                Status = DriverStatus.Available,
                Rating = 4.8,
                CompletedDeliveries = 1250,
                CurrentLocation = new GeoLocation { Latitude = 37.7749, Longitude = -122.4194 },
                Stats = new DriverStats
                {
                    AverageDeliveryTimeMinutes = 22,
                    AverageRating = 4.8,
                    TotalDeliveries = 1250,
                    DeliveriesToday = 8,
                    EarningsToday = 125.50m,
                    AcceptanceRate = 0.92
                }
            },
            new DeliveryDriver
            {
                Id = "driver-2",
                Name = "Maria Garcia",
                Phone = "555-0102",
                VehicleType = "Bike",
                LicensePlate = "BIKE001",
                Status = DriverStatus.Available,
                Rating = 4.9,
                CompletedDeliveries = 890,
                CurrentLocation = new GeoLocation { Latitude = 37.7849, Longitude = -122.4094 }
            }
        });
        
        _customers.AddRange(new[]
        {
            new Customer
            {
                Id = "cust-1",
                Name = "Alice Johnson",
                Email = "alice@example.com",
                Phone = "555-0201",
                SavedAddresses = new List<Address>
                {
                    new Address 
                    { 
                        Street = "100 Pine St", 
                        City = "San Francisco", 
                        State = "CA", 
                        ZipCode = "94111" 
                    }
                },
                RegisteredAt = DateTime.UtcNow.AddMonths(-6),
                Loyalty = new LoyaltyProgram
                {
                    Points = 250,
                    Tier = "Silver",
                    OrdersThisMonth = 5,
                    SpentThisMonth = 125.50m
                }
            }
        });
    }
}