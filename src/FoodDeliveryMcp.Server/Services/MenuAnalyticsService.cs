using FoodDeliveryMcp.Server.Models;
using Microsoft.Extensions.Logging;

namespace FoodDeliveryMcp.Server.Services;

/// <summary>
/// Service for analyzing menu data and providing insights
/// </summary>
public class MenuAnalyticsService
{
    private readonly DataStore _dataStore;
    private readonly ILogger<MenuAnalyticsService> _logger;

    public MenuAnalyticsService(DataStore dataStore, ILogger<MenuAnalyticsService> logger)
    {
        _dataStore = dataStore;
        _logger = logger;
    }

    /// <summary>
    /// Calculates price statistics for a restaurant's menu
    /// </summary>
    public async Task<PriceSummary> GetPriceSummaryAsync(string restaurantId)
    {
        // TODO: Implement price summary calculation
        // - Calculate average price across all items
        // - Find most and least expensive items
        // - Calculate average price by category
        // - Handle edge cases (empty menu, single item, etc.)
        
        var summary = new PriceSummary
        {
            RestaurantId = restaurantId,
            // TODO: Fill in calculated values
        };

        return await Task.FromResult(summary);
    }

    /// <summary>
    /// Analyzes menu by categories
    /// </summary>
    public async Task<CategoryBreakdown> GetCategoryBreakdownAsync(string restaurantId)
    {
        // TODO: Implement category analysis
        // - Count items per category
        // - Calculate average price per category
        // - Find most/least popular categories (if order data available)
        // - Calculate category percentage of total menu
        
        var breakdown = new CategoryBreakdown
        {
            RestaurantId = restaurantId,
            // TODO: Fill in analysis results
        };

        return await Task.FromResult(breakdown);
    }

    /// <summary>
    /// Analyzes preparation times to identify bottlenecks
    /// </summary>
    public async Task<PreparationAnalysis> GetPreparationAnalysisAsync(string restaurantId)
    {
        // TODO: Implement preparation time analysis
        // - Find items with longest prep times
        // - Calculate average prep time
        // - Identify categories with longest prep times
        // - Find quick-prep items (under 10 minutes)
        
        var analysis = new PreparationAnalysis
        {
            RestaurantId = restaurantId,
            // TODO: Fill in analysis results
        };

        return await Task.FromResult(analysis);
    }

    /// <summary>
    /// Finds items that haven't been ordered recently (mock data for demo)
    /// </summary>
    public async Task<List<MenuItem>> GetSlowMovingItemsAsync(string restaurantId, int topN = 5)
    {
        // TODO: In a real system, this would query order history
        // For this challenge, you can:
        // - Return items with lowest prices (assumption: less popular)
        // - Or return items with specific tags
        // - Or randomly select items for demo purposes
        
        var slowMovers = new List<MenuItem>();
        
        return await Task.FromResult(slowMovers);
    }

    /// <summary>
    /// Calculates profit margins (simplified - using price as proxy)
    /// </summary>
    public async Task<List<MenuItemProfitability>> GetHighMarginItemsAsync(string restaurantId, int topN = 5)
    {
        // TODO: Calculate profitability
        // In a real system, this would use cost data
        // For this challenge:
        // - Use price as a proxy for margin
        // - Or use category-based assumptions (e.g., beverages = high margin)
        // - Return top N items by estimated margin
        
        var highMarginItems = new List<MenuItemProfitability>();
        
        return await Task.FromResult(highMarginItems);
    }

    /// <summary>
    /// Helper method to validate dietary tags
    /// </summary>
    public bool IsValidDietaryTag(string tag)
    {
        var validTags = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "vegan", "vegetarian", "gluten-free", "dairy-free",
            "nut-free", "kosher", "halal", "keto", "paleo",
            "low-carb", "low-fat", "sugar-free", "organic"
        };
        
        return validTags.Contains(tag);
    }

    /// <summary>
    /// Helper method to validate category names
    /// </summary>
    public bool IsValidCategory(string category)
    {
        var validCategories = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "Appetizers", "Starters", "Mains", "Entrees",
            "Desserts", "Beverages", "Drinks", "Sides",
            "Salads", "Soups", "Kids Menu", "Specials"
        };
        
        return validCategories.Contains(category);
    }
}

#region Analytics Models

public class PriceSummary
{
    public string RestaurantId { get; set; } = string.Empty;
    public decimal AveragePrice { get; set; }
    public MenuItemSummary? MostExpensive { get; set; }
    public MenuItemSummary? LeastExpensive { get; set; }
    public Dictionary<string, decimal> PriceByCategory { get; set; } = new();
    public decimal MedianPrice { get; set; }
    public int TotalItems { get; set; }
}

public class MenuItemSummary
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Category { get; set; } = string.Empty;
}

public class CategoryBreakdown
{
    public string RestaurantId { get; set; } = string.Empty;
    public Dictionary<string, CategoryStats> Categories { get; set; } = new();
    public string MostPopularCategory { get; set; } = string.Empty;
    public string LeastPopularCategory { get; set; } = string.Empty;
}

public class CategoryStats
{
    public int ItemCount { get; set; }
    public decimal AveragePrice { get; set; }
    public decimal PercentageOfMenu { get; set; }
    public List<string> TopItems { get; set; } = new();
}

public class PreparationAnalysis
{
    public string RestaurantId { get; set; } = string.Empty;
    public double AveragePreparationMinutes { get; set; }
    public List<MenuItemSummary> LongestPrepItems { get; set; } = new();
    public List<MenuItemSummary> QuickPrepItems { get; set; } = new();
    public Dictionary<string, double> AveragePrepByCategory { get; set; } = new();
    public List<string> Bottlenecks { get; set; } = new();
}

public class MenuItemProfitability
{
    public MenuItem Item { get; set; } = new();
    public decimal EstimatedMargin { get; set; }
    public decimal MarginPercentage { get; set; }
    public string ProfitabilityRating { get; set; } = string.Empty; // "High", "Medium", "Low"
}

#endregion