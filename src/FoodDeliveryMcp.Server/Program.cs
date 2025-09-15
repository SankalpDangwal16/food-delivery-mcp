using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using FoodDeliveryMcp.Server.Services;
using FoodDeliveryMcp.Server.Controllers;
using FoodDeliveryMcp.Server.Mcp;
using FoodDeliveryMcp.Server.Tools;

var builder = Host.CreateApplicationBuilder(args);

// Keep console logging
builder.Logging.AddConsole();

// Add file logging (writes to logs.txt in project root)
//builder.Logging.AddFile("logs/food-delivery-mcp.log");

// Configure logging to console for debugging
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.SetMinimumLevel(LogLevel.Warning); // Only log warnings and errors
//uilder.Logging.SetMinimumLevel(LogLevel.Information);

builder.Services.AddHttpClient();

// Register core services
builder.Services.AddSingleton<DataStore>();

// Register business services
builder.Services.AddSingleton<RestaurantService>();
builder.Services.AddSingleton<OrderService>();
builder.Services.AddSingleton<DeliveryService>();
builder.Services.AddSingleton<PricingService>();

// Register MCP services
builder.Services.AddTransient<DemoController>();
builder.Services.AddSingleton<McpServer>();
builder.Services.AddSingleton<ToolsManager>();

// Register custom service for secret menu feature
builder.Services.AddSingleton<MenuManagerTool>(); 
builder.Services.AddSingleton<MenuAnalyticsService>(); 
// Simplified ToolsManager always returns success for write operations

var host = builder.Build();

// Create cancellation token for graceful shutdown
var cts = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) =>
{
    e.Cancel = true;
    cts.Cancel();
};

// Run the MCP server
var mcpServer = host.Services.GetRequiredService<McpServer>();


await mcpServer.RunAsync(cts.Token);