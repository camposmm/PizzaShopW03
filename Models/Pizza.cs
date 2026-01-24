namespace PizzaShopW03.Models;

public class Pizza
{
    public int Id { get; init; }
    public string Name { get; init; } = "";
    public string Description { get; init; } = "";
    public decimal Price { get; init; }

    // ✅ Must include extension, e.g. "buffalo-chicken.jpg"
    public string ImageName { get; init; } = "";

    public bool IsVegetarian { get; init; }
}