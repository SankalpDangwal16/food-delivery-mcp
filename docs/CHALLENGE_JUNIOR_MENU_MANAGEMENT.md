# Junior Challenge: Secret Menu System 🔒

## Challenge Overview
**Duration**: 2-3 hours  
**Level**: Junior Developer  
**Focus**: MCP Tool Development with Time-Based Features in C#

Welcome! In this challenge, you'll build a Secret Menu System using the Model Context Protocol (MCP). This tests your understanding of timezone handling, time-based access control, and creative problem-solving in C#.

## Background
The Food Delivery platform wants to create excitement with "Secret Menus" - exclusive items only available during a special time window. These hidden menus appear only between **3:00 PM - 4:00 PM Melbourne time (AEDT/AEST)** each day, creating a sense of exclusivity and urgency.

Your task is to implement an MCP tool that manages these secret menus with proper time validation and creative menu items.

## What You'll Build

### Core Tool (Required)

#### `secret_menu_get` Tool
Retrieve a restaurant's secret menu during the exclusive time window.

**Parameters**:
- `restaurantId`: string (required) - The restaurant to get the secret menu for

**Time Window**: 
- Only accessible between 3:00 PM - 4:00 PM Melbourne time
- Must handle both AEDT (UTC+11) and AEST (UTC+10) correctly

**Example Usage**:
```json
{
  "restaurantId": "rest_001"
}
```

**Expected Output (Within Time Window)**:
```json
{
  "success": true,
  "restaurantName": "Mario's Italian",
  "secretMenuAvailable": true,
  "currentMelbourneTime": "2024-03-15T15:30:00+11:00",
  "secretItems": [
    {
      "id": "secret_001",
      "name": "The Godfather Burger",
      "description": "A burger so good, it's an offer you can't refuse",
      "price": 19.99,
      "tags": ["exclusive", "secret", "limited"],
      "mysteryIngredient": "???",
      "availableQuantity": 10
    },
    {
      "id": "secret_002",
      "name": "Midnight Sun Pasta",
      "description": "Black squid ink pasta with golden truffle sauce",
      "price": 24.99,
      "tags": ["exclusive", "secret", "vegetarian"],
      "mysteryIngredient": "???",
      "availableQuantity": 5
    }
  ],
  "nextAvailableTime": "Tomorrow at 3:00 PM Melbourne time"
}
```

**Expected Output (Outside Time Window)**:
```json
{
  "success": false,
  "secretMenuAvailable": false,
  "currentMelbourneTime": "2024-03-15T14:59:00+11:00",
  "message": "The secret menu is only available between 3:00 PM - 4:00 PM Melbourne time",
  "nextAvailableTime": "Today at 3:00 PM Melbourne time",
  "timeUntilAvailable": "1 minute"
}
```

## Technical Requirements

### 1. Code Structure
Create these files:
```
src/FoodDeliveryMcp.Server/
├── Tools/
│   └── SecretMenuTool.cs            # Your main tool implementation
├── Services/
│   └── SecretMenuService.cs         # Business logic for secret menus
└── Models/
    └── SecretMenu/
        └── SecretMenuItem.cs         # Model for secret menu items
```

### 2. Data Storage Considerations
**Important**: This system is **stateless with in-memory storage only** (no database).

You need to decide:
- **Where to store secret menu items?**
  - Option A: Add to `DataStore` class with other collections
  - Option B: Generate dynamically on each request
  - Option C: Store within existing `Restaurant` model
  - Option D: Create separate in-memory cache in your service

- **Implications of no persistence:**
  - Server restart = all data resets
  - "Limited quantity" tracking is temporary
  - Consider if secret items should be consistent or random

Think about trade-offs between simplicity and functionality!

### 3. Time Handling Requirements
- **Must use Melbourne timezone** (Australia/Melbourne)
- Handle daylight saving transitions correctly
- Display times in user-friendly format
- Calculate "time until available" accurately
- Use `TimeZoneInfo` or `NodaTime` for timezone conversions

### 4. Creative Freedom
You have complete creative freedom for:
- Secret menu item names and descriptions
- Pricing strategies
- Mystery ingredients
- Item themes (can be restaurant-specific)
- Limited quantity mechanics
- Special tags or categories

### 5. Validation Requirements
- Restaurant ID must exist
- Time validation must be precise to the minute
- Handle timezone conversion errors gracefully
- Validate that secret items don't conflict with regular menu

### 6. Unit Test Requirements (Mandatory)
Create comprehensive unit tests covering:

```csharp
// SecretMenuToolTests.cs
[TestClass]
public class SecretMenuToolTests
{
    [TestMethod]
    public void GetSecretMenu_WithinTimeWindow_ReturnsMenu()
    {
        // Test that menu is returned during 3-4 PM Melbourne time
    }

    [TestMethod]
    public void GetSecretMenu_OutsideTimeWindow_ReturnsError()
    {
        // Test that appropriate error is returned outside hours
    }

    [TestMethod]
    public void GetSecretMenu_AtExactBoundaries_HandlesCorrectly()
    {
        // Test 3:00:00 PM (should work) and 4:00:00 PM (should not)
    }

    [TestMethod]
    public void GetSecretMenu_InvalidRestaurant_ReturnsError()
    {
        // Test with non-existent restaurant ID
    }

    [TestMethod]
    public void GetSecretMenu_DaylightSavingTransition_HandlesCorrectly()
    {
        // Test during DST transitions
    }
}
```

### 7. Business Rules
- Each restaurant should have 2-5 unique secret items
- Secret items should be significantly different from regular menu
- Prices can be premium (but reasonable)
- Include fun, creative descriptions
- Consider adding "limited quantity" mechanics

## Implementation Tips

### Data Storage Decision Guide
```csharp
// Option A: Extend DataStore (Most structured)
public class DataStore {
    private readonly ConcurrentBag<SecretMenuItem> _secretMenus = new();
    // Add getter, initialization, etc.
}

// Option B: Dynamic generation (Most stateless)
public SecretMenuItem[] GenerateSecretMenu(string restaurantId) {
    var random = new Random(restaurantId.GetHashCode());
    // Generate consistent items based on restaurant ID seed
}

// Option C: Extend Restaurant model (Simplest)
public class Restaurant {
    public List<SecretMenuItem> SecretMenu { get; set; } = new();
}
```

### Melbourne Time Handling
```csharp
// Example: Getting current Melbourne time
var melbourneZone = TimeZoneInfo.FindSystemTimeZoneById("AUS Eastern Standard Time");
var melbourneTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, melbourneZone);

// Check if within secret menu hours
var isAvailable = melbourneTime.Hour == 15; // 3 PM hour
```

### Secret Menu Item Structure
```csharp
public class SecretMenuItem : MenuItem
{
    public string MysteryIngredient { get; set; } = "???";
    public int AvailableQuantity { get; set; }
    public DateTime LastAvailable { get; set; }
    public string SpecialStory { get; set; } // Fun backstory about the dish
}
```

## Evaluation Criteria

### Must Have (70%)
- [ ] `secret_menu_get` tool implemented and working
- [ ] Correct Melbourne timezone handling
- [ ] Time window validation (3-4 PM only)
- [ ] Creative secret menu items (minimum 2 per restaurant)
- [ ] At least 5 comprehensive unit tests
- [ ] Proper error handling and validation

### Should Have (20%)
- [ ] User-friendly time displays
- [ ] "Next available time" calculation
- [ ] Creative and engaging item descriptions
- [ ] Restaurant-specific themed items
- [ ] Clean, well-documented code

### Nice to Have (10%)
- [ ] Limited quantity tracking
- [ ] Special effects or ASCII art in responses
- [ ] Dynamic pricing based on demand
- [ ] Secret menu history/analytics
- [ ] Easter eggs in descriptions

## Getting Started

### Step 1: Set Up Your Workspace
```bash
# Clone the repository
git clone [repository-url]
cd food-delivery-mcp

# Create your working branch
git checkout -b junior-challenge-secret-menu-[your-name]
```

### Step 2: Understand the Existing Code
Review these key files:
- `Models/Restaurants/MenuItem.cs` - Base menu item structure
- `Models/Restaurants/Restaurant.cs` - Restaurant structure
- `Services/RestaurantService.cs` - Existing restaurant operations
- `Services/DataStore.cs` - In-memory data storage

### Step 3: Implement Your Solution
1. Create the `SecretMenuItem` model
2. Implement timezone handling logic
3. Create creative secret menu items
4. Build the `secret_menu_get` tool
5. Write comprehensive unit tests
6. Test edge cases (boundaries, DST, etc.)

### Step 4: Test Your Implementation
```csharp
// Manual test example
var result = await secretMenuTool.ExecuteTool("secret_menu_get", new
{
    restaurantId = "rest_001"
});

// Should return secret menu if between 3-4 PM Melbourne time
// Should return friendly error message otherwise
```

## Creative Inspiration

### Theme Ideas for Secret Menus
- **Italian Restaurant**: Mafia-themed items ("The Godfather Burger", "Witness Protection Pizza")
- **Japanese Restaurant**: Anime-inspired dishes ("Dragon Roll Z", "Studio Ghibli Ramen")
- **Mexican Restaurant**: Lucha Libre items ("El Santo's Secret Tacos", "Masked Burrito")
- **Burger Joint**: Conspiracy theory burgers ("Area 51 Burger", "Illuminati Fries")

### Mystery Ingredient Ideas
- "Chef's grandmother's secret spice blend"
- "Sauce aged in whiskey barrels"
- "Herb grown only in our rooftop garden"
- "Spice blend from a lost civilization"

## Submission Checklist

Before submitting, ensure:
- [ ] `secret_menu_get` tool works correctly
- [ ] Melbourne time validation is accurate
- [ ] At least 5 unit tests pass
- [ ] Secret items are creative and engaging
- [ ] Code handles edge cases gracefully
- [ ] Time window (3-4 PM) is enforced
- [ ] Code follows C# conventions
- [ ] No hardcoded times (use proper timezone conversion)

## Questions to Consider

As you work, think about:
1. How would you handle customers in different timezones viewing the menu?
2. What makes a secret menu item feel special and exclusive?
3. How would you prevent abuse of the time-limited system?
4. What analytics would be useful for restaurant owners?
5. How would you scale this for global restaurants with local secret menu times?

## Resources

- [TimeZoneInfo Documentation](https://docs.microsoft.com/en-us/dotnet/api/system.timezoneinfo)
- [NodaTime Library](https://nodatime.org/) (optional, for advanced timezone handling)
- [MCP Documentation](https://modelcontextprotocol.io)
- [C# Unit Testing with MSTest](https://docs.microsoft.com/en-us/dotnet/core/testing/unit-testing-with-mstest)

## Need Help?

If you get stuck:
1. Start with hardcoded secret items, then add creativity
2. Test timezone logic separately first
3. Use debugging to verify Melbourne time calculations
4. Remember: creative and fun is better than complex

Good luck! Make those secret menus memorable! 🎭🍔🎯