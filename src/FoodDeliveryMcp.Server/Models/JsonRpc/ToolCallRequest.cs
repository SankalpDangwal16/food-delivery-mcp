using System.Text.Json;
using System.Text.Json.Serialization;

namespace FoodDeliveryMcp.Server.Models.JsonRpc;

public class ToolCallRequest
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = "";
    
    [JsonPropertyName("arguments")]
    public JsonElement? Arguments { get; set; }
}