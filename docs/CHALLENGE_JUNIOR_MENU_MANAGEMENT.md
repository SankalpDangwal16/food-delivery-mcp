# Junior Challenge: Restaurant Menu Management System 🟢

## Challenge Overview
**Duration**: 2-3 hours  
**Level**: Junior Developer  
**Focus**: MCP Tool Development in C#

Welcome! In this challenge, you'll build a Menu Management System using the Model Context Protocol (MCP). This tests your understanding of how MCP tools work and your C# programming skills.

## Background
The Food Delivery platform needs better tools for restaurants to manage their menus. Currently, restaurants struggle with:
- Bulk price updates during inflation
- Finding items that meet dietary restrictions
- Generating attractive daily specials
- Understanding menu performance

Your task is to create MCP tools that solve these problems.

## What You'll Build

### Core Tools (Required)

#### 1. `menu_bulk_update` Tool
Update prices for multiple menu items at once.

**Parameters**:
- `restaurantId`: string (required)
- `category`: string (optional, e.g., "Appetizers", "Mains")
- `updateType`: "percentage" | "fixed"
- `updateValue`: decimal (e.g., 10 for 10% or $10)
- `reason`: string (for audit trail)

**Example Usage**:
```json
{
  "restaurantId": "rest_001",
  "category": "Appetizers",
  "updateType": "percentage",
  "updateValue": 10,
  "reason": "Annual inflation adjustment"
}
```

**Expected Output**:
```json
{
  "updatedCount": 5,
  "updates": [
    {
      "itemId": "item_001",
      "itemName": "Spring Rolls",
      "oldPrice": 8.99,
      "newPrice": 9.89
    }
  ],
  "totalPriceIncrease": 4.50
}
```

#### 2. `menu_dietary_filter` Tool
Find menu items matching specific dietary requirements.

**Parameters**:
- `restaurantId`: string (required)
- `dietaryRestrictions`: string[] (e.g., ["vegan", "gluten-free"])
- `maxPrice`: decimal (optional)
- `sortBy`: "price" | "popularity" | "name"

**Example Usage**:
```json
{
  "restaurantId": "rest_001",
  "dietaryRestrictions": ["vegan", "gluten-free"],
  "maxPrice": 25.00,
  "sortBy": "price"
}
```

#### 3. `menu_special_generator` Tool
Automatically generate daily special recommendations.

**Parameters**:
- `restaurantId`: string (required)
- `strategy`: "promote_slow_movers" | "maximize_profit" | "seasonal"
- `numberOfSpecials`: int (1-5)
- `discountPercentage`: decimal (5-30)

**Expected Behavior**:
- For "promote_slow_movers": Select least ordered items
- For "maximize_profit": Select high-margin items
- For "seasonal": Select items with seasonal tags

#### 4. `menu_analytics` Tool
Provide insights about the menu.

**Parameters**:
- `restaurantId`: string (required)
- `analysisType`: "price_summary" | "category_breakdown" | "preparation_analysis"

**Expected Output for "price_summary"**:
```json
{
  "averagePrice": 15.99,
  "mostExpensive": {
    "name": "Ribeye Steak",
    "price": 45.99
  },
  "leastExpensive": {
    "name": "Side Salad",
    "price": 4.99
  },
  "priceByCategory": {
    "Appetizers": 8.50,
    "Mains": 22.00,
    "Desserts": 7.25
  }
}
```

## Technical Requirements

### 1. Code Structure
Create these files:
```
src/FoodDeliveryMcp.Server/
├── Tools/
│   └── MenuManagerTool.cs          # Your main tool implementation
├── Services/
│   └── MenuAnalyticsService.cs     # Business logic service
└── Models/
    └── MenuManagementModels.cs     # DTOs and response models (if needed)
```

### 2. Validation Requirements
- All restaurant IDs must exist
- Price updates cannot make items negative
- Discount percentages must be between 5% and 30%
- Category names should be validated against existing categories
- Dietary restrictions should use predefined tags

### 3. Error Handling
Implement proper error responses:
```csharp
if (restaurant == null)
{
    return new ToolResult
    {
        Error = "Restaurant not found",
        ErrorCode = "RESTAURANT_NOT_FOUND"
    };
}
```

### 4. Business Rules
- Price changes should be rounded to 2 decimal places
- Special discounts should not reduce price below cost (if cost data available)
- Bulk updates should be transactional (all succeed or all fail)
- Generate audit logs for price changes

## Evaluation Criteria

### Must Have (70%)
- [ ] All 4 tools implemented and working
- [ ] Proper input validation
- [ ] Error handling for edge cases
- [ ] Clean, readable C# code
- [ ] Follows SOLID principles

### Should Have (20%)
- [ ] Unit tests (minimum 5 test cases)
- [ ] Efficient LINQ queries
- [ ] Proper async/await usage
- [ ] Documentation comments

### Nice to Have (10%)
- [ ] Caching strategy
- [ ] Performance optimization
- [ ] Additional creative features

## Getting Started

### Step 1: Set Up Your Workspace
```bash
# Clone the repository
git clone [repository-url]
cd food-delivery-mcp

# Create your working branch
git checkout -b junior-challenge-[your-name]
```

### Step 2: Understand the Existing Code
Review these key files:
- `Models/MenuItem.cs` - Menu item structure
- `Models/Restaurant.cs` - Restaurant structure
- `Services/RestaurantService.cs` - Existing restaurant operations
- `Services/DataStore.cs` - In-memory data storage

### Step 3: Implement Your Solution
1. Start with the simplest tool (`menu_analytics`)
2. Test each tool individually
3. Add validation and error handling
4. Write unit tests
5. Document your code

### Step 4: Test Your Implementation
Use the MCP client to test your tools:
```csharp
// Example test in Program.cs
var result = await menuManager.ExecuteTool("menu_bulk_update", new
{
    restaurantId = "rest_001",
    category = "Appetizers",
    updateType = "percentage",
    updateValue = 10,
    reason = "Test update"
});
```

## Sample Data Structure

You'll work with these existing models:
```csharp
public class MenuItem
{
    public string Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public decimal Price { get; set; }
    public string Category { get; set; }
    public bool IsAvailable { get; set; }
    public List<string> Tags { get; set; }  // e.g., ["vegan", "spicy"]
    public int PreparationTimeMinutes { get; set; }
    public List<string> Allergens { get; set; }
}

public class Restaurant
{
    public string Id { get; set; }
    public string Name { get; set; }
    public List<MenuItem> Menu { get; set; }
    // ... other properties
}
```

## Tips for Success

### Do's ✅
- Start simple, then add complexity
- Use LINQ for data manipulation
- Validate inputs early
- Return meaningful error messages
- Follow C# naming conventions
- Use dependency injection

### Don'ts ❌
- Don't modify existing service interfaces
- Don't use reflection unnecessarily
- Don't ignore null checks
- Don't hardcode values
- Don't skip error handling

## Bonus Challenges (If Time Permits)

### Level 1: Menu Combinations
Create a tool that suggests combo meals based on popular item pairings.

### Level 2: Smart Pricing
Implement dynamic pricing based on time of day and demand.

### Level 3: Nutritional Analysis
Add nutritional filtering and health score calculations.

## Submission Checklist

Before submitting, ensure:
- [ ] All required tools are implemented
- [ ] Code compiles without warnings
- [ ] At least 5 unit tests pass
- [ ] README updated with setup instructions
- [ ] Code follows C# conventions
- [ ] No sensitive data in code
- [ ] Commit messages are descriptive

## Questions to Consider

As you work, think about:
1. How does MCP make this system more flexible than a traditional API?
2. What validation is most important for data integrity?
3. How would you scale this for thousands of restaurants?
4. What caching strategy would improve performance?
5. How would you handle concurrent menu updates?

## Resources

- [MCP Documentation](https://modelcontextprotocol.io)
- [C# LINQ Reference](https://docs.microsoft.com/en-us/dotnet/csharp/linq/)
- [Async/Await Best Practices](https://docs.microsoft.com/en-us/dotnet/csharp/async)
- Existing codebase in `src/FoodDeliveryMcp.Server/`

## Need Help?

If you get stuck:
1. Review the existing `RestaurantService.cs` for patterns
2. Check the error messages carefully
3. Use the debugger to step through your code
4. Remember: simple working code is better than complex broken code

Good luck! We're excited to see your solution. 🚀