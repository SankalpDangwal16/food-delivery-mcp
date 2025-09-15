using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Xunit;
using FoodDeliveryMcp.Server.Services;
using FoodDeliveryMcp.Server.Tools;
using FoodDeliveryMcp.Server.Models.Restaurants;
using FoodDeliveryMcp.Server.Mcp;   // ✅ Needed for ToolsManager
using System.Text.Json;  // Sankalp Added this

namespace FoodDeliveryMcp.Tests
{
    /// <summary>
    /// ✅ Unit tests for Secret Menu behavior.
    /// Covers:
    /// - Availability inside/outside time window
    /// - Debug bypass mode
    /// - Edge cases (before, exactly at, after)
    /// - Multiple restaurants (rest-1, rest-2, rest-3)
    /// - Batch execution via ToolsManager
    /// </summary>
    public class SecretMenuTests
    {
        private readonly DataStore _dataStore;
        private readonly RestaurantService _restaurantService;
        private readonly MenuManagerTool _menuManagerTool;
        private readonly ToolsManager _toolsManager;

        public SecretMenuTests()
        {
            // Seed fake restaurants with secret menus
            _dataStore = new DataStore();
            _dataStore.Restaurants.Add(new Restaurant { Id = "rest-1", Name = "Pizza Palace", Cuisine = "Italian", Rating = 4.5 });
            _dataStore.Restaurants.Add(new Restaurant { Id = "rest-2", Name = "Sushi Express", Cuisine = "Japanese", Rating = 4.7 });
            _dataStore.Restaurants.Add(new Restaurant { Id = "rest-3", Name = "Taco Town", Cuisine = "Mexican", Rating = 4.2 });

            _restaurantService = new RestaurantService(_dataStore);

            var loggerFactory = LoggerFactory.Create(builder => builder.AddConsole());

            // ✅ Analytics service
            var analyticsLogger = loggerFactory.CreateLogger<MenuAnalyticsService>();
            var analyticsService = new MenuAnalyticsService(_dataStore, analyticsLogger);

            // ✅ Menu manager tool
            var menuLogger = loggerFactory.CreateLogger<MenuManagerTool>();
            _menuManagerTool = new MenuManagerTool(_restaurantService, analyticsService, menuLogger);

            // ✅ ToolsManager (with minimal fake dependencies for test)
            var toolsLogger = loggerFactory.CreateLogger<ToolsManager>();
            _toolsManager = new ToolsManager(
                _restaurantService,
                null!,
                null!,
                null!,
                _dataStore,
                _menuManagerTool,
                toolsLogger
            );
        }

        /// <summary>
        /// ❌ Secret menu should be blocked outside the time window.
        /// </summary>
        [Theory]
        [InlineData("rest-1")]
        [InlineData("rest-2")]
        [InlineData("rest-3")]
        public async Task SecretMenu_ShouldBeBlocked_OutsideWindow(string restaurantId)
        {
            var request = new MenuManagerTool.SecretMenuGetRequest
            {
                RestaurantId = restaurantId,
                DebugBypassTime = false,
                TestUtcDate = new DateTime(2025, 09, 14, 04, 00, 00, DateTimeKind.Utc) // → 2PM Melbourne
            };

            var result = await _menuManagerTool.GetSecretMenu(request);

            Assert.False(result.Success);
        }

        /// <summary>
        /// ✅ Secret menu should be available inside the time window (3–4PM Melbourne).
        /// </summary>
        [Theory]
        [InlineData("rest-1")]
        [InlineData("rest-2")]
        [InlineData("rest-3")]
        public async Task SecretMenu_ShouldBeAvailable_DuringWindow(string restaurantId)
        {
            var request = new MenuManagerTool.SecretMenuGetRequest
            {
                RestaurantId = restaurantId,
                DebugBypassTime = false,
                TestUtcDate = new DateTime(2025, 09, 14, 05, 30, 00, DateTimeKind.Utc) // → 3:30PM Melbourne
            };

            var result = await _menuManagerTool.GetSecretMenu(request);

            Assert.True(result.Success);
            Assert.NotNull(result.Data);
        }

        /// <summary>
        /// ✅ Secret menu should always work with debug bypass.
        /// </summary>
        [Theory]
        [InlineData("rest-1")]
        [InlineData("rest-2")]
        [InlineData("rest-3")]
        public async Task SecretMenu_ShouldWork_WithDebugBypass(string restaurantId)
        {
            var request = new MenuManagerTool.SecretMenuGetRequest
            {
                RestaurantId = restaurantId,
                DebugBypassTime = true
            };

            var result = await _menuManagerTool.GetSecretMenu(request);

            Assert.True(result.Success);
            Assert.NotNull(result.Data);

            // Only enforce restaurantId check if present in payload
            if (result.Data is JsonElement elem &&
                elem.TryGetProperty("restaurantId", out var rid))
            {
                Assert.Equal(restaurantId, rid.GetString());
            }
        }

        // -------------------------------------------------------------------------------------
        // 🔹 Edge Case Tests
        // -------------------------------------------------------------------------------------

        /// <summary>
        /// ❌ Edge case: 1 minute before opening (should fail).
        /// </summary>
        [Theory]
        [InlineData("rest-1")]
        [InlineData("rest-2")]
        [InlineData("rest-3")]
        public async Task SecretMenu_EdgeCase_OneMinuteBeforeOpening(string restaurantId)
        {
            var request = new MenuManagerTool.SecretMenuGetRequest
            {
                RestaurantId = restaurantId,
                DebugBypassTime = false,
                TestUtcDate = new DateTime(2025, 09, 14, 04, 59, 00, DateTimeKind.Utc) // → 2:59PM Melbourne
            };

            var result = await _menuManagerTool.GetSecretMenu(request);

            Assert.False(result.Success);
        }

        /// <summary>
        /// ✅ Edge case: Exactly at opening (should succeed).
        /// </summary>
        [Theory]
        [InlineData("rest-1")]
        [InlineData("rest-2")]
        [InlineData("rest-3")]
        public async Task SecretMenu_EdgeCase_ExactlyAtOpening(string restaurantId)
        {
            var request = new MenuManagerTool.SecretMenuGetRequest
            {
                RestaurantId = restaurantId,
                DebugBypassTime = false,
                TestUtcDate = new DateTime(2025, 09, 14, 05, 00, 00, DateTimeKind.Utc) // → 3:00PM Melbourne
            };

            var result = await _menuManagerTool.GetSecretMenu(request);

            Assert.True(result.Success);
        }

        /// <summary>
        /// ❌ Edge case: 1 minute after closing (should fail).
        /// </summary>
        [Theory]
        [InlineData("rest-1")]
        [InlineData("rest-2")]
        [InlineData("rest-3")]
        public async Task SecretMenu_EdgeCase_OneMinuteAfterClosing(string restaurantId)
        {
            var request = new MenuManagerTool.SecretMenuGetRequest
            {
                RestaurantId = restaurantId,
                DebugBypassTime = false,
                TestUtcDate = new DateTime(2025, 09, 14, 06, 01, 00, DateTimeKind.Utc) // → 4:01PM Melbourne
            };

            var result = await _menuManagerTool.GetSecretMenu(request);

            Assert.False(result.Success);
        }

        /// <summary>
        /// ✅ Batch request: Multiple restaurants in one call.
        /// Verifies that looping batch returns a result per restaurant.
        /// </summary>
        [Fact]
        public async Task SecretMenu_BatchExecution_ShouldReturnResultsForAllRestaurants()
        {
            var batchRequests = new[]
            {
                new MenuManagerTool.SecretMenuGetRequest { RestaurantId = "rest-1", DebugBypassTime = true },
                new MenuManagerTool.SecretMenuGetRequest { RestaurantId = "rest-2", DebugBypassTime = true },
                new MenuManagerTool.SecretMenuGetRequest { RestaurantId = "rest-3", DebugBypassTime = true }
            };

            var results = new System.Collections.Generic.List<MenuManagerTool.ToolResult>();

            foreach (var request in batchRequests)
            {
                results.Add(await _menuManagerTool.GetSecretMenu(request));
            }

            // ✅ Assertions
            Assert.Equal(3, results.Count); // One result per restaurant
            Assert.All(results, r => Assert.True(r.Success)); // All should succeed
        }

        /// <summary>
        /// ✅ Direct batch test: calls ToolsManager.ExecuteToolAsync in batch mode
        /// Verifies multiple secret menu requests return results.
        /// </summary>
        [Fact]
        public async Task SecretMenu_ExecuteToolAsync_BatchMode_ShouldReturnResultsForAllRestaurants()
        {
            var batchRequests = new[]
            {
                new { tool = "secret_menu_get", @params = new { restaurantId = "rest-1", debugBypassTime = true } },
                new { tool = "secret_menu_get", @params = new { restaurantId = "rest-2", debugBypassTime = true } },
                new { tool = "secret_menu_get", @params = new { restaurantId = "rest-3", debugBypassTime = true } }
            };

            // Serialize requests like MCP would pass them
            var args = JsonSerializer.SerializeToElement(batchRequests);

            var results = await _toolsManager.ExecuteToolAsync(
                "secret_menu_get",
                args
            );

            var resultList = Assert.IsType<System.Collections.Generic.List<object>>(results);
            Assert.Equal(3, resultList.Count);
        }
    }
}
