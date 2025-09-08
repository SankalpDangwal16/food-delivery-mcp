# Junior Challenge: Secret Menu System 🔒

## Challenge Overview
**Duration**: 2-3 hours  
**Level**: Junior Developer  
**Focus**: MCP Tool Development with Time-Based Features in C#

Welcome! In this challenge, you'll build a Secret Menu System using the Model Context Protocol (MCP). This tests your understanding of MCP concepts, timezone handling, time-based access control, and creative problem-solving in C#.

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

### 1. Time Handling Requirements
- **Must use Melbourne timezone** (Australia/Melbourne)
- Handle daylight saving transitions correctly
- Display times in user-friendly format
- Calculate "time until available" accurately

### 2. Creative Freedom
You have complete creative freedom for:
- Secret menu item names and descriptions
- Pricing strategies
- Mystery ingredients
- Item themes (can be restaurant-specific)
- Limited quantity mechanics
- Special tags or categories

### 3. Business Rules
- Each restaurant should have 2-5 unique secret items
- Secret items should be significantly different from regular menu
- Prices can be premium (but reasonable)
- Include fun, creative descriptions
- Consider adding "limited quantity" mechanics

<!-- INTERNAL EVALUATION CRITERIA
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
END INTERNAL EVALUATION CRITERIA -->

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

Good luck! Make those secret menus memorable! 🎭🍔🎯