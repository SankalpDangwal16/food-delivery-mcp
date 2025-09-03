using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using FoodDeliveryMcp.Server.Services;
using FoodDeliveryMcp.Server.Controllers;
using FoodDeliveryMcp.Server.Mcp;

var builder = Host.CreateApplicationBuilder(args);

// Configure logging to file only (not console) to avoid interfering with JSON-RPC
builder.Logging.ClearProviders();
// For now, disable all logging to avoid any console output
// Later we can add file logging with proper package

builder.Services.AddHttpClient();

builder.Services.AddSingleton<RestaurantService>();
builder.Services.AddSingleton<OrderService>();
builder.Services.AddSingleton<DeliveryService>();
builder.Services.AddSingleton<PricingService>();
builder.Services.AddSingleton<DataStore>();
builder.Services.AddTransient<DemoController>();
builder.Services.AddSingleton<McpServer>();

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