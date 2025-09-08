using System.Text.Json.Serialization;

namespace FoodDeliveryMcp.Server.Models.JsonRpc;

public class JsonRpcErrorResponse
{
    [JsonPropertyName("jsonrpc")]
    public string JsonRpc { get; set; } = "2.0";
    
    [JsonPropertyName("id")]
    public object? Id { get; set; }
    
    [JsonPropertyName("error")]
    public JsonRpcError? Error { get; set; }
}