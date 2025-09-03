# Food Delivery MCP Server

A Model Context Protocol (MCP) server that simulates a food delivery platform, designed as an interactive coding assessment tool for candidates. This server provides a comprehensive set of tools, resources, and prompts to test various software engineering skills.

## Overview

The Food Delivery MCP Server implements a complete food delivery ecosystem with restaurants, customers, drivers, orders, and dynamic pricing. Candidates can interact with the server through Claude Desktop or other MCP clients to demonstrate their problem-solving abilities across various challenges.

## Features

### 🍔 Restaurant Management
- CRUD operations for restaurants and menus
- Location-based restaurant search
- Dynamic menu management
- Real-time availability updates

### 📦 Order Processing
- Order creation with validation
- Status tracking and updates
- Concurrent order handling
- Order history management

### 🚗 Delivery Operations
- Driver assignment algorithms
- Route optimization
- Real-time location tracking
- Batch delivery support

### 💰 Dynamic Pricing
- Surge pricing based on demand
- Discount and promo code system
- Loyalty rewards program
- Bundle pricing optimization

### 📊 Analytics & Resources
- Performance metrics
- Popular items tracking
- Driver statistics
- Revenue analytics

## Quick Start

### Prerequisites
- .NET 9.0 SDK or later
- Claude Desktop (or any MCP-compatible client)

### Installation

1. **Clone the repository:**
   ```bash
   git clone https://github.com/propel-ventures/food-delivery-mcp.git
   cd food-delivery-mcp
   ```

2. **Build the server (IMPORTANT):**
   ```bash
   dotnet build src/FoodDeliveryMcp.Server -c Release
   ```

3. **Configure Claude Desktop:**
   
   Edit your Claude Desktop config file:
   - macOS: `~/Library/Application Support/Claude/claude_desktop_config.json`
   - Windows: `%APPDATA%\Claude\claude_desktop_config.json`
   
   Add the food-delivery server:
   ```json
   {
     "mcpServers": {
       "food-delivery": {
         "command": "/absolute/path/to/food-delivery-mcp/src/FoodDeliveryMcp.Server/bin/Release/net9.0/FoodDeliveryMcp.Server"
       }
     }
   }
   ```
   
   **Note:** Replace `/absolute/path/to` with your actual path to the repository.

4. **Restart Claude Desktop** and the server will be available!

### Testing the Server

Test the server manually:
```bash
echo '{"method":"tools/list","params":{},"jsonrpc":"2.0","id":1}' | dotnet run --project src/FoodDeliveryMcp.Server --no-build
```

## Available Tools (16)

### Restaurant Management
- `search_restaurants` - Search by cuisine, rating, or availability
- `get_restaurant_details` - Get detailed restaurant information
- `get_menu` - Retrieve restaurant menu
- `get_nearby_restaurants` - Find restaurants by location
- `add_menu_item` - Add items to restaurant menus

### Order Processing
- `create_order` - Create new customer orders
- `get_order_status` - Check order status
- `update_order_status` - Update order progress
- `get_customer_orders` - Retrieve order history

### Delivery Operations
- `find_optimal_driver` - Smart driver assignment
- `assign_driver` - Manual driver assignment
- `get_driver_status` - Driver location and status
- `optimize_delivery_route` - Route optimization

### Pricing System
- `calculate_surge_price` - Dynamic pricing calculation
- `apply_promo_code` - Apply discounts
- `calculate_delivery_fee` - Distance-based fees

## Resources (5)
- `menu://popular` - Popular menu items
- `analytics://restaurant-performance` - Restaurant metrics
- `analytics://driver-stats` - Driver statistics
- `data://active-orders` - Active orders monitoring
- `data://customer-insights` - Customer behavior data

## Challenge Prompts (6)
- `optimize_delivery_route` - Route optimization challenge
- `implement_surge_pricing` - Dynamic pricing algorithm
- `handle_concurrent_orders` - Concurrency challenge
- `loyalty_rewards_system` - Loyalty program design
- `fraud_detection` - Fraud detection system
- `realtime_tracking` - Real-time tracking implementation

## Documentation
- [Setup Guide](docs/SETUP.md) - Detailed setup instructions
- [Challenges](docs/CHALLENGES.md) - Coding challenge descriptions
- [MCP Client Config](docs/MCP_CLIENT_CONFIG.md) - Client configuration guide

## For Candidates

This server provides a realistic food delivery platform environment for demonstrating your coding skills. Use the available tools to:
1. Explore the system capabilities
2. Implement solutions to the challenge prompts
3. Build creative features using the provided APIs
4. Show your problem-solving approach

## License
MIT
