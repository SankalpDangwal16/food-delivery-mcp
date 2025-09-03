namespace FoodDeliveryMcp.Server.Models.Pricing;

public class DiscountResult
{
    public bool Success { get; set; }
    public decimal DiscountAmount { get; set; }
    public string Message { get; set; } = string.Empty;
}