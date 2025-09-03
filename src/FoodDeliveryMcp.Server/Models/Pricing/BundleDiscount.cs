namespace FoodDeliveryMcp.Server.Models.Pricing;

public class BundleDiscount
{
    public string BundleName { get; set; } = string.Empty;
    public decimal DiscountAmount { get; set; }
    public bool Applied { get; set; }
}