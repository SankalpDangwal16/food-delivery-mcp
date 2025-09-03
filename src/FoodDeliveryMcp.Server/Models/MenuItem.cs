namespace FoodDeliveryMcp.Server.Models;

public class MenuItem
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Category { get; set; } = string.Empty;
    public bool IsAvailable { get; set; } = true;
    public List<string> Tags { get; set; } = new();
    public int PreparationTimeMinutes { get; set; }
    public NutritionalInfo? Nutrition { get; set; }
    public List<string> Allergens { get; set; } = new();
}

public class NutritionalInfo
{
    public int Calories { get; set; }
    public double ProteinGrams { get; set; }
    public double CarbsGrams { get; set; }
    public double FatGrams { get; set; }
    public double FiberGrams { get; set; }
    public double SodiumMg { get; set; }
}