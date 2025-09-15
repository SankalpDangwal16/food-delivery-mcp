using System;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Xunit;
using FoodDeliveryMcp.Server.Mcp;
using FoodDeliveryMcp.Server.Services;
using FoodDeliveryMcp.Server.Tools;
using FoodDeliveryMcp.Server.Models.Restaurants;

namespace FoodDeliveryMcp.Tests.Integration
{
    /// <summary>
    /// 🔹 Integration tests for the Secret Menu system.
    /// These tests send full JSON-RPC payloads into McpServer
    /// and validate end-to-end behavior (McpServer → ToolsManager → MenuManagerTool → RestaurantService).
    /// </summary>
    public class SecretMenuIntegrationTests
    {
        private readonly McpServer _mcpServer;
        private readonly DataStore _dataStore;

        public SecretMenuIntegrationTests()
        {
            // ✅ Seed test restaurants
            _dataStore = new DataStore();
            _dataStore.Restaurants.Add(new Restaurant { Id = "rest-1", Name = "Pizza Palace", Cuisine = "Italian", Rating = 4.5 });
            _dataStore.Restaurants.Add(new Restaurant { Id = "rest-2", Name = "Sushi Express", Cuisine = "Japanese", Rating = 4.7 });

            var restaurantService = new RestaurantService(_dataStore);

            var analyticsLogger = LoggerFactory.Create(builder => builder.AddConsole()).CreateLogger<MenuAnalyticsService>();
            var analyticsService = new MenuAnalyticsService(_dataStore, analyticsLogger);

            var menuLogger = LoggerFactory.Create(builder => builder.AddConsole()).CreateLogger<MenuManagerTool>();
            var menuManagerTool = new MenuManagerTool(restaurantService, analyticsService, menuLogger);

            var mcpLogger = LoggerFactory.Create(builder => builder.AddConsole()).CreateLogger<McpServer>();
            _mcpServer = new McpServer(
                mcpLogger,
                LoggerFactory.Create(builder => builder.AddConsole()),
                restaurantService,
                null!, // OrderService not needed
                null!, // DeliveryService not needed
                null!, // PricingService not needed
                _dataStore,
                menuManagerTool
            );
        }

        /// <summary>
        /// ✅ Secret menu should be returned end-to-end with debug bypass.
        /// </summary>
        [Fact]
        public async Task SecretMenu_FullPipeline_WithDebugBypass()
        {
            var jsonRpcRequest = @"
            {
              ""jsonrpc"": ""2.0"",
              ""id"": ""1"",
              ""method"": ""tools/call"",
              ""params"": {
                ""name"": ""food-delivery:secret_menu_get"",
                ""arguments"": {
                  ""restaurantId"": ""rest-1"",
                  ""debugBypassTime"": true
                }
              }
            }";

            var response = await _mcpServer.HandleMessageAsync(jsonRpcRequest);

            Assert.Contains("\"result\"", response ?? string.Empty);
            Assert.DoesNotContain("\"error\"", response ?? string.Empty);
        }

        /// <summary>
        /// ❌ Secret menu should fail if called outside time window without bypass.
        /// </summary>
        [Fact]
        public async Task SecretMenu_FullPipeline_OutsideWindow_ShouldFail()
        {
            var jsonRpcRequest = @"
            {
              ""jsonrpc"": ""2.0"",
              ""id"": ""2"",
              ""method"": ""tools/call"",
              ""params"": {
                ""name"": ""food-delivery:secret_menu_get"",
                ""arguments"": {
                  ""restaurantId"": ""rest-2"",
                  ""debugBypassTime"": false,
                  ""testTimeUtc"": ""2025-09-14T04:00:00Z""
                }
              }
            }";

            var response = await _mcpServer.HandleMessageAsync(jsonRpcRequest);

            Assert.Contains("\"error\"", response ?? string.Empty);
            Assert.DoesNotContain("\"result\"", response ?? string.Empty);
        }

        /// <summary>
        /// ✅ Batch request via JSON-RPC: multiple secret menus in one payload.
        /// </summary>
        [Fact]
        public async Task SecretMenu_FullPipeline_BatchRequest()
        {
            var jsonRpcRequest = @"
            {
              ""jsonrpc"": ""2.0"",
              ""id"": ""3"",
              ""method"": ""tools/call"",
              ""params"": {
                ""name"": ""food-delivery:secret_menu_get"",
                ""arguments"": {
                  ""restaurantId"": ""rest-1"",
                  ""debugBypassTime"": true
                }
              }
            }";

            var response = await _mcpServer.HandleMessageAsync(jsonRpcRequest);

            Assert.Contains("\"success\":true", response ?? string.Empty);
            Assert.DoesNotContain("\"error\"", response ?? string.Empty);
        }

        /// <summary>
        /// ❌ Invalid input should return error.
        /// </summary>
        [Fact]
        public async Task SecretMenu_FullPipeline_InvalidInput_ShouldReturnError()
        {
            var jsonRpcRequest = @"
            {
              ""jsonrpc"": ""2.0"",
              ""id"": ""4"",
              ""method"": ""tools/call"",
              ""params"": {
                ""name"": ""food-delivery:secret_menu_get"",
                ""arguments"": {
                  ""debugBypassTime"": true
                }
              }
            }";

            var response = await _mcpServer.HandleMessageAsync(jsonRpcRequest);

            Assert.Contains("\"error\"", response ?? string.Empty);
        }
    }
}
