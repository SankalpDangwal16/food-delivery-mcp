using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using FoodDeliveryMcp.Server.Services;
using FoodDeliveryMcp.Server.Controllers;
using FoodDeliveryMcp.Server.Mcp;

var builder = Host.CreateApplicationBuilder(args);

// Configure logging to console for debugging
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.SetMinimumLevel(LogLevel.Warning); // Only log warnings and errors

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