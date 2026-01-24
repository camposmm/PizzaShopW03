namespace PizzaShopW03.Models;

public class OrderItem
{
    public int PizzaId { get; set; }
    public Pizza Pizza { get; set; } = default!;
    public int Quantity { get; set; } = 1;

    public decimal TotalPrice => Pizza.Price * Quantity;
}