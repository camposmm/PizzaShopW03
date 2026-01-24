namespace PizzaShopW03.Models;

public class Order
{
    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
    public List<OrderItem> Items { get; set; } = new();

    public decimal Total => Items.Sum(i => i.TotalPrice);
}