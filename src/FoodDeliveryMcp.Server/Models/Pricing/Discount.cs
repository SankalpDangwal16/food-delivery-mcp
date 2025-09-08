namespace FoodDeliveryMcp.Server.Models.Pricing;

public class Discount
{
    public string Code { get; set; } = string.Empty;
    public DiscountType Type { get; set; }
    public decimal Value { get; set; }
    public decimal MinimumOrderAmount { get; set; }
    public decimal? MaxDiscountAmount { get; set; }
    public DateTime ExpiresAt { get; set; }
}