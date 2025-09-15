using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Logging;
using FoodDeliveryMcp.Server.Services;
using FoodDeliveryMcp.Server.Models.JsonRpc;

using FoodDeliveryMcp.Server.Tools;

// Import custom MCP tools namespace (includes MenuManagerTool and secret_menu_get implementation)
namespace FoodDeliveryMcp.Server.Mcp;

public class McpServer
{
    private readonly ILogger<McpServer> _logger;
    private readonly ToolsManager _toolsManager;
    private readonly ResourcesManager _resourcesManager;
    private readonly PromptsManager _promptsManager;
    private readonly JsonSerializerOptions _jsonOptions;

    public McpServer(
        ILogger<McpServer> logger,
        ILoggerFactory loggerFactory,
        RestaurantService restaurantService,
        OrderService orderService,
        DeliveryService deliveryService,
        PricingService pricingService,
        DataStore dataStore,

        // Added MenuManagerTool ------------------------------------------------
        MenuManagerTool menuManagerTool)
    {
        _logger = logger;
        _toolsManager = new ToolsManager(
            restaurantService,
            orderService,
            deliveryService,
            pricingService,
            dataStore,
        // Added menuManagerTool-----------------------------------------------------------------------------------
            menuManagerTool,
            loggerFactory.CreateLogger<ToolsManager>());
        //---------------------------------------------------------------------------------------------------------------------------------
        _resourcesManager = new ResourcesManager(
            restaurantService,
            orderService,
            deliveryService,
            dataStore);
        _promptsManager = new PromptsManager();

        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            WriteIndented = false
        };
    }

    public async Task RunAsync(CancellationToken cancellationToken)
    {
        Console.Error.WriteLine("MCP Server starting...");
        _logger.LogDebug("MCP Server starting...");

        using var stdin = Console.OpenStandardInput();
        using var stdout = Console.OpenStandardOutput();
        using var reader = new StreamReader(stdin);
        using var writer = new StreamWriter(stdout) { AutoFlush = true };

        while (!cancellationToken.IsCancellationRequested)
        {
            try
            {
                var line = await reader.ReadLineAsync(cancellationToken);
                if (line == null) break;

                Console.Error.WriteLine($"Received line: {line}");

                // MCP sends messages directly as JSON lines, not with Content-Length headers
                var json = line;
                _logger.LogDebug("Received request: {Json}", json);

                // Process the request
                var response = await ProcessRequestAsync(json);
                Console.Error.WriteLine($"Response: {(response != null ? "Has response" : "No response (notification)")}");

                // Only send response if it's not null (notifications don't get responses)
                if (response != null)
                {
                    // Send the response as a single line of JSON
                    var responseJson = JsonSerializer.Serialize(response, _jsonOptions);
                    await writer.WriteLineAsync(responseJson);
                    await writer.FlushAsync(cancellationToken);

                    Console.Error.WriteLine($"Sent response: {responseJson}");
                    _logger.LogDebug("Sent response: {Json}", responseJson);
                }
                else
                {
                    _logger.LogDebug("No response sent (notification)");
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error processing request: {ex.Message}");
                _logger.LogError(ex, "Error processing request");
            }
        }
    }

    private async Task<object?> ProcessRequestAsync(string json)
    {
        try
        {
            var request = JsonSerializer.Deserialize<JsonRpcRequest>(json, _jsonOptions);
            if (request == null)
            {
                return CreateErrorResponse(null, -32700, "Parse error");
            }

            Console.Error.WriteLine($"Processing method: {request.Method}, ID: {request.Id}");

            return request.Method switch
            {
                "initialize" => HandleInitialize(request),
                "notifications/initialized" => HandleInitialized(request),
                "tools/list" => HandleToolsList(request),
                "tools/call" => await HandleToolsCallAsync(request),
                "resources/list" => HandleResourcesList(request),
                "resources/read" => await HandleResourcesReadAsync(request),
                "prompts/list" => HandlePromptsList(request),
                "prompts/get" => HandlePromptsGet(request),
                _ => CreateErrorResponse(request.Id, -32601, "Method not found")
            };
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing request: {ex.Message}");
            Console.Error.WriteLine($"Stack trace: {ex.StackTrace}");
            _logger.LogError(ex, "Error processing request");
            return CreateErrorResponse(null, -32603, "Internal error");
        }
    }

    private static object HandleInitialize(JsonRpcRequest request)
    {
        return new JsonRpcResponse
        {
            JsonRpc = "2.0",
            Id = request.Id,
            Result = new
            {
                protocolVersion = "2025-06-18",
                capabilities = new
                {
                    tools = new { listChanged = true },
                    resources = new { listChanged = true },
                    prompts = new { listChanged = true }
                },
                serverInfo = new
                {
                    name = "food-delivery-mcp",
                    version = "1.0.0"
                }
            }
        };
    }

    private static object HandleInitialized(JsonRpcRequest request)
    {
        // No response needed for initialized notification (it's a notification, not a request)
        // Return null to indicate no response should be sent
        return null!;
    }

    private object HandleToolsList(JsonRpcRequest request)
    {
        var tools = _toolsManager.GetToolsList();

        return new JsonRpcResponse
        {
            JsonRpc = "2.0",
            Id = request.Id,
            Result = new { tools }
        };
    }

    private async Task<object> HandleToolsCallAsync(JsonRpcRequest request)
    {

        var toolCallRequest = JsonSerializer.Deserialize<ToolCallRequest>(
            request.Params?.GetRawText() ?? "{}", _jsonOptions);

        if (toolCallRequest == null || string.IsNullOrEmpty(toolCallRequest.Name))
        {
            return CreateErrorResponse(request.Id, -32602, "Invalid params");
        }

        try
        {
            var result = await _toolsManager.ExecuteToolAsync(toolCallRequest.Name, toolCallRequest.Arguments);

            return new JsonRpcResponse
            {
                JsonRpc = "2.0",
                Id = request.Id,
                Result = new
                {
                    content = new[]
                    {
                        new
                        {
                            type = "text",
                            text = JsonSerializer.Serialize(result, _jsonOptions)
                        }
                    }
                }
            };
        }
        catch (Exception ex)
        {
            return CreateErrorResponse(request.Id, -32603, ex.Message);
        }
    }


    private object HandleResourcesList(JsonRpcRequest request)
    {
        return new JsonRpcResponse
        {
            JsonRpc = "2.0",
            Id = request.Id,
            Result = _resourcesManager.GetResourcesList()
        };
    }

    private async Task<object> HandleResourcesReadAsync(JsonRpcRequest request)
    {
        try
        {
            var uri = request.Params?.TryGetProperty("uri", out var u) == true ? u.GetString() : null;
            if (string.IsNullOrEmpty(uri))
            {
                return CreateErrorResponse(request.Id, -32602, "URI is required");
            }

            var result = await _resourcesManager.ReadResourceAsync(uri);
            return new JsonRpcResponse
            {
                JsonRpc = "2.0",
                Id = request.Id,
                Result = result
            };
        }
        catch (Exception ex)
        {
            return CreateErrorResponse(request.Id, -32603, ex.Message);
        }
    }

    private object HandlePromptsList(JsonRpcRequest request)
    {
        return new JsonRpcResponse
        {
            JsonRpc = "2.0",
            Id = request.Id,
            Result = _promptsManager.GetPromptsList()
        };
    }

    private object HandlePromptsGet(JsonRpcRequest request)
    {
        try
        {
            var name = request.Params?.TryGetProperty("name", out var n) == true ? n.GetString() : null;
            if (string.IsNullOrEmpty(name))
            {
                return CreateErrorResponse(request.Id, -32602, "Prompt name is required");
            }

            var result = _promptsManager.GetPrompt(name);
            return new JsonRpcResponse
            {
                JsonRpc = "2.0",
                Id = request.Id,
                Result = result
            };
        }
        catch (Exception ex)
        {
            return CreateErrorResponse(request.Id, -32603, ex.Message);
        }
    }

    private static object CreateErrorResponse(object? id, int code, string message)
    {
        return new JsonRpcErrorResponse
        {
            JsonRpc = "2.0",
            Id = id,
            Error = new JsonRpcError
            {
                Code = code,
                Message = message
            }
        };
    }
    // <summary>-------------------------------------------------------------------------------------------
    // Handles an incoming JSON message by processing it through the MCP request pipeline.
    // 
    // <param name="json">The raw JSON request payload to process.</param>
    // <returns>
    // A serialized JSON response string.  
    // Returns <c>string.Empty</c> if the request represents a notification  
    // (notifications do not generate responses).
    // </summary>------------------------------------------------------------------------------------------------------------------
    public async Task<string> HandleMessageAsync(string json)
    {
        var response = await ProcessRequestAsync(json);

        // Notifications may return null → just return empty string
        if (response == null)
            return string.Empty;

        return JsonSerializer.Serialize(response, _jsonOptions);
    }

}
//------------------------------------------------------------------------------------------------------
