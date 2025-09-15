using FoodDeliveryMcp.Server.Models.Common;
using FoodDeliveryMcp.Server.Models.Customers;
using FoodDeliveryMcp.Server.Models.Delivery;
using FoodDeliveryMcp.Server.Models.Orders;
using FoodDeliveryMcp.Server.Models.Restaurants;
using FoodDeliveryMcp.Server.Services;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace FoodDeliveryMcp.Server.Tools;

/// <summary>
/// MCP Tool for managing restaurant menus with bulk operations and analytics
/// </summary>
public class MenuManagerTool
{
    private readonly RestaurantService _restaurantService;
    private readonly MenuAnalyticsService _analyticsService;
    private readonly ILogger<MenuManagerTool> _logger;

    public MenuManagerTool(
        RestaurantService restaurantService,
        MenuAnalyticsService analyticsService,
        ILogger<MenuManagerTool> logger)
    {
        _restaurantService = restaurantService;
        _analyticsService = analyticsService;
        _logger = logger;
        _logger.LogInformation("Secret menu class loaded...");
    }

    /// <summary>
    /// Tool: menu_bulk_update
    /// Updates prices for multiple menu items at once
    /// </summary>
    public async Task<ToolResult> BulkUpdatePrices(BulkUpdateRequest request)
    {
        try
        {
            // TODO: Implement validation
            // - Check if restaurant exists
            // - Validate updateType is "percentage" or "fixed"
            // - Ensure updateValue is reasonable (not negative for fixed, reasonable percentage)

            // TODO: Get restaurant and menu items

            // TODO: Filter by category if provided

            // TODO: Apply price updates
            // - Calculate new prices based on updateType
            // - Round to 2 decimal places
            // - Ensure prices don't go negative

            // TODO: Create audit log entry

            // TODO: Return summary of changes

            return new ToolResult
            {
                Success = false,
                Message = "Not implemented yet"
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in BulkUpdatePrices");
            return new ToolResult
            {
                Success = false,
                Error = "An error occurred while updating prices",
                ErrorCode = "UPDATE_ERROR"
            };
        }
    }

    /// <summary>
    /// Tool: menu_dietary_filter
    /// Finds menu items matching dietary restrictions
    /// </summary>
    public async Task<ToolResult> FilterByDietary(DietaryFilterRequest request)
    {
        try
        {
            // TODO: Validate restaurant exists

            // TODO: Get menu items

            // TODO: Filter by dietary restrictions
            // - Check if item tags contain all required restrictions
            // - Apply price filter if provided

            // TODO: Sort results based on sortBy parameter

            // TODO: Return filtered and sorted items

            return new ToolResult
            {
                Success = false,
                Message = "Not implemented yet"
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in FilterByDietary");
            return new ToolResult
            {
                Success = false,
                Error = "An error occurred while filtering menu items",
                ErrorCode = "FILTER_ERROR"
            };
        }
    }

    /// <summary>
    /// Tool: menu_special_generator
    /// Generates daily special recommendations
    /// </summary>
    public async Task<ToolResult> GenerateSpecials(SpecialGeneratorRequest request)
    {
        // TODO: Implement the special generation logic
        // Strategy patterns:
        // - "promote_slow_movers": Items with lowest order count
        // - "maximize_profit": Items with highest margin
        // - "seasonal": Items with seasonal tags

        return new ToolResult
        {
            Success = false,
            Message = "Not implemented yet"
        };
    }

    /// <summary>
    /// Tool: menu_analytics
    /// Provides analytics and insights about the menu
    /// </summary>
    public async Task<ToolResult> GetMenuAnalytics(AnalyticsRequest request)
    {
        // TODO: Delegate to MenuAnalyticsService
        // Analysis types:
        // - "price_summary": Price statistics
        // - "category_breakdown": Metrics by category
        // - "preparation_analysis": Prep time bottlenecks

        return new ToolResult
        {
            Success = false,
            Message = "Not implemented yet"
        };
    }


    //--------------------------------------------------------------------------------------------------------------
    // Implemented Get Secret Menu method:
    // Retrieves the secret menu for a restaurant.
    // Only available between 3–4 PM Melbourne time (unless DebugBypassTime is true).
    // Validates restaurant ID and existence.
    // Returns availability info if outside the window.
    // When available, builds themed secret items with random mystery ingredients.
    //----------------------------------------------------------------------------------------------------------------------------


    public async Task<ToolResult> GetSecretMenu(SecretMenuGetRequest request)
    {
        try
        {
            _logger.LogInformation("food-delivery:secret_menu_get called for {RestaurantId}, DebugBypass={Bypass}, TestTimeUtc={TestTime}",
            request.RestaurantId, request.DebugBypassTime, request.TestUtcDate);

            // Validate DebugBypassTime
            // (This catches cases where deserialization passes weird values like "yes", "1", "maybe")
            if (!(request.DebugBypassTime == true || request.DebugBypassTime == false))
            {
                return new ToolResult
                {
                    Success = false,
                    Message = "Invalid value for DebugBypassTime. Must be true or false."
                };
            }


            // Step 1: Validate restaurantId
            if (string.IsNullOrWhiteSpace(request.RestaurantId))
            {
                return new ToolResult
                {
                    Success = false,
                    Message = "RestaurantId is required."
                };
            }

            // Step 2: Lookup restaurant
            var restaurant = await _restaurantService.GetRestaurantByIdAsync(request.RestaurantId);
            if (restaurant == null)
            {
                return new ToolResult
                {
                    Success = false,
                    Message = $"Restaurant {request.RestaurantId} not found."
                };
            }

        //-----------------------------------------------------------------------------------------------------------------------------
        // Implemented Daylight Saving Time Logic here  
        //-----------------------------------------------------------------------------------------------------------------------------
            // --- Melbourne time (DST-safe) ---
            var melTime = GetMelbourneNow(request.TestUtcDate);

            // --- New cleaner window calculation ---
            var windowStart = melTime.Date.AddHours(15); // 3:00 PM
            var windowEnd = melTime.Date.AddHours(16);   // 4:00 PM

            var withinWindow = melTime >= windowStart && melTime < windowEnd;

            // Block unless bypass requested
            if (!request.DebugBypassTime && !withinWindow)
            {
                // Compute next available window
                DateTimeOffset nextAvailable;
                if (melTime < windowStart)
                    nextAvailable = windowStart; // later today
                else
                    nextAvailable = windowStart.AddDays(1); // tomorrow

                var timeUntil = nextAvailable - melTime;

                return new ToolResult
                {
                    Success = false,
                    Data = new
                    {
                        secretMenuAvailable = false,
                        currentMelbourneTime = melTime.ToString("yyyy-MM-ddTHH:mm:sszzz"),
                        message = "The secret menu is only available between 3:00 PM – 4:00 PM Melbourne time.",
                        nextAvailableTime = DescribeNextWindow(nextAvailable, melTime),
                        timeUntilAvailable = FormatDuration(timeUntil)
                    }
                };
            }
            //------------------------------------------------------------------------------------------------------------------------
            // --- Mystery ingredients pool ---
            //------------------------------------------------------------------------------------------------------------------------
            var mysteryIngredients = new[]
            {
                "Chef's grandmother's secret spice blend",
                "Sauce aged in whiskey barrels",
                "Herb grown only in our rooftop garden",
                "Spice blend from a lost civilization",
                "Truffle dust from hidden forests",
                "Fermented chili from ancient recipes"
            };
            var rng = new Random();

            // --- Unique secret items per restaurant (2–5 items) ---
           
            //object[] secretItems = request.RestaurantId switch 
            var secretItems = (request.RestaurantId switch
            {
                // 🍕 Italian Restaurant (Mafia / Classic Cinema Theme)
                "rest-1" => new object[]
                {
                new {
                    id = "secret_it_001",
                    name = "The Godfather Pizza",
                    description = "Truffle oil, prosciutto, and ‘family recipe’ sauce.",
                    price = 19.99m,
                    tags = new[] { "exclusive", "mafia", "limited" },
                    availableQuantity = rng.Next(4, 10),
                    mysteryIngredient = mysteryIngredients[rng.Next(mysteryIngredients.Length)]
                },
                new {
                    id = "secret_it_002",
                    name = "Midnight Sun Pasta",
                    description = "Black squid ink pasta with golden truffle sauce.",
                    price = 29.99m,
                    tags = new[] { "exclusive", "secret", "vegetarian" },
                    availableQuantity = rng.Next(1, 3), // very rare
                    mysteryIngredient = mysteryIngredients[rng.Next(mysteryIngredients.Length)]
                },
                new {
                    id = "secret_it_003",
                    name = "Witness Protection Calzone",
                    description = "Stuffed with surprise fillings changes every day.",
                    price = 24.50m,
                    tags = new[] { "mystery", "chef’s choice" },
                    availableQuantity = rng.Next(2, 5),
                    mysteryIngredient = mysteryIngredients[rng.Next(mysteryIngredients.Length)]
                }
            },

                // 🍣 Japanese Restaurant (Anime / Samurai Theme)
                "rest-2" => new object[]
                {
                new {
                    id = "secret_jp_001",
                    name = "Dragon Roll Z",
                    description = "Flaming spicy tuna roll with neon avocado glow.",
                    price = 18.99m,
                    tags = new[] { "exclusive", "anime", "spicy" },
                    availableQuantity = rng.Next(3, 8),
                    mysteryIngredient = mysteryIngredients[rng.Next(mysteryIngredients.Length)]
                },
                new {
                    id = "secret_jp_002",
                    name = "Studio Ghibli Ramen",
                    description = "A whimsical broth that changes flavor mid-bite.",
                    price = 22.00m,
                    tags = new[] { "mystery", "chef’s choice" },
                    availableQuantity = rng.Next(2, 6),
                    mysteryIngredient = mysteryIngredients[rng.Next(mysteryIngredients.Length)]
                },
                new {
                    id = "secret_jp_003",
                    name = "Samurai Shadow Nigiri",
                    description = "Black rice nigiri served under the cover of darkness.",
                    price = 27.99m,
                    tags = new[] { "exclusive", "samurai", "dark" },
                    availableQuantity = rng.Next(1, 3), // ultra-rare
                    mysteryIngredient = mysteryIngredients[rng.Next(mysteryIngredients.Length)]
                }
            },

                // 🍔 Burger Joint (Conspiracy Theme)
                "rest-3" => new object[]
                {
                new {
                    id = "secret_bg_001",
                    name = "Area 51 Burger",
                    description = "Triple-patty burger glowing with alien-green sauce.",
                    price = 19.99m,
                    tags = new[] { "conspiracy", "secret", "spicy" },
                    availableQuantity = rng.Next(2, 6),
                    mysteryIngredient = mysteryIngredients[rng.Next(mysteryIngredients.Length)]
                },
                new {
                    id = "secret_bg_002",
                    name = "Illuminati Fries",
                    description = "Cheese pyramid fries with mysterious ‘all-seeing’ sauce.",
                    price = 9.50m,
                    tags = new[] { "exclusive", "secret" },
                    availableQuantity = rng.Next(6, 15),
                    mysteryIngredient = mysteryIngredients[rng.Next(mysteryIngredients.Length)]
                },
                new {
                    id = "secret_bg_003",
                    name = "The Blackout Shake",
                    description = "Charcoal vanilla shake that hides its true flavor until the last sip.",
                    price = 11.00m,
                    tags = new[] { "mystery", "dark" },
                    availableQuantity = rng.Next(3, 7),
                    mysteryIngredient = mysteryIngredients[rng.Next(mysteryIngredients.Length)]
                },
                new {
                    id = "secret_bg_004",
                    name = "Flat Earth Patty Melt",
                    description = "A burger with suspiciously straight edges — coincidence?",
                    price = 14.75m,
                    tags = new[] { "conspiracy", "exclusive" },
                    availableQuantity = rng.Next(2, 5),
                    mysteryIngredient = mysteryIngredients[rng.Next(mysteryIngredients.Length)]
                }
            },

                // Fallback
                _ => new object[]
                {
                    new {
                        id = "secret_generic_001",
                        name = "Mystery Dish",
                        description = "Nobody knows what’s inside — not even the chef.",
                        price = 12.99m,
                        tags = new[] { "fallback", "mystery" },
                        availableQuantity = rng.Next(5, 15),
                        mysteryIngredient = mysteryIngredients[rng.Next(mysteryIngredients.Length)]
                }
            }
            }).ToList();


            // If we’re currently within window, compute “time until close” (friendly)
            var timeUntilClose = windowEnd - melTime;
            if (request.DebugBypassTime && !withinWindow)
            {
                // For bypassed runs, pretend we’re inside and compute a virtual 60 min window
                timeUntilClose = TimeSpan.FromMinutes(60);
            }

            return new ToolResult
            {
                Success = true,
                Data = new
                {
                    restaurantName = restaurant.Name,
                    secretMenuAvailable = true,
                    currentMelbourneTime = melTime.ToString("yyyy-MM-ddTHH:mm:sszzz"),
                    timeUntilClose = FormatDuration(timeUntilClose),
                    secretItems,
                    nextAvailableTime = DescribeNextWindow(windowStart.AddDays(1), melTime) // always “tomorrow 3pm”
                }
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in GetSecretMenu");
            return new ToolResult
            {
                Success = false,
                Error = "An error occurred while retrieving secret menu",
                ErrorCode = "SECRET_MENU_ERROR"
            };
        }
    }

    //--------------------------------------------------------------------------------------------------------
    // Implemented Datetime offset that can be handeled in mac or windows
    //--------------------------------------------------------------------------------------------------------
      private DateTimeOffset GetMelbourneNow(DateTimeOffset? overrideUtc = null)
    {
        TimeZoneInfo tz;
        try
        {
            tz = TimeZoneInfo.FindSystemTimeZoneById("AUS Eastern Standard Time"); // Windows
        }
        catch (TimeZoneNotFoundException)
        {
            tz = TimeZoneInfo.FindSystemTimeZoneById("Australia/Melbourne"); // Linux/macOS
        }

        var utc = overrideUtc ?? DateTimeOffset.UtcNow;
        return TimeZoneInfo.ConvertTime(utc, tz);
    }

    private static string FormatDuration(TimeSpan span)
    {
        if (span.TotalSeconds < 1) return "0 minutes";
        var parts = new List<string>();
        if (span.Days > 0) parts.Add($"{span.Days} day{(span.Days == 1 ? "" : "s")}");
        if (span.Hours > 0) parts.Add($"{span.Hours}h");
        if (span.Minutes > 0) parts.Add($"{span.Minutes}m");
        return string.Join(" ", parts);
    }

    private string DescribeNextWindow(DateTimeOffset nextStart, DateTimeOffset melNow)
    {
        var melToday = melNow.Date;

        string label;
        if (nextStart.Date == melToday)
            label = "Today";
        else if (nextStart.Date == melToday.AddDays(1))
            label = "Tomorrow";
        else
            label = nextStart.ToString("dddd");

        return $"{label} at 3:00 PM Melbourne time";
    }

    #region Request/Response Models

    public class BulkUpdateRequest
    {
        public string RestaurantId { get; set; } = string.Empty;
        public string? Category { get; set; }
        public string UpdateType { get; set; } = "percentage"; // "percentage" or "fixed"
        public decimal UpdateValue { get; set; }
        public string Reason { get; set; } = string.Empty;
    }

    public class DietaryFilterRequest
    {
        public string RestaurantId { get; set; } = string.Empty;
        public List<string> DietaryRestrictions { get; set; } = new();
        public decimal? MaxPrice { get; set; }
        public string SortBy { get; set; } = "name"; // "price", "popularity", "name"
    }

    public class SpecialGeneratorRequest
    {
        public string RestaurantId { get; set; } = string.Empty;
        public string Strategy { get; set; } = "promote_slow_movers";
        public int NumberOfSpecials { get; set; } = 3;
        public decimal DiscountPercentage { get; set; } = 15;
    }

    public class AnalyticsRequest
    {
        public string RestaurantId { get; set; } = string.Empty;
        public string AnalysisType { get; set; } = "price_summary";
    }

    public class ToolResult
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
        public object? Data { get; set; }
        public string? Error { get; set; }
        public string? ErrorCode { get; set; }
    }

    #endregion

    #region Helper Classes

    /// <summary>
    /// Helper class for tracking price updates
    /// </summary>
    public class PriceUpdateRecord
    {
        public string ItemId { get; set; } = string.Empty;
        public string ItemName { get; set; } = string.Empty;
        public decimal OldPrice { get; set; }
        public decimal NewPrice { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string Reason { get; set; } = string.Empty;
    }

    /// <summary>
    /// Helper class for special recommendations
    /// </summary>
    public class SpecialRecommendation
    {
        public MenuItem Item { get; set; } = new();
        public decimal OriginalPrice { get; set; }
        public decimal SpecialPrice { get; set; }
        public decimal DiscountPercentage { get; set; }
        public string RecommendationReason { get; set; } = string.Empty;
    }
    /// <summary>
    /// Added new class  SecretMenuGetrequest --- Sankalp---------------------------------------------------------------------------
    /// </summary>
    public class SecretMenuGetRequest
    {
        public string RestaurantId { get; set; } = string.Empty;

       // Optional: debug override to bypass time checks
        public bool DebugBypassTime { get; set; } = false;
        
        // Optional override for testing DST 
        public DateTimeOffset? TestUtcDate { get; set; }
    }

    //---------------------------------------------------------------------------------------------------------------------------------
    #endregion
}

