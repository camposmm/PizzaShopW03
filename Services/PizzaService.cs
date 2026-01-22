using PizzaShopW03.Models;

namespace PizzaShopW03.Services;

public class PizzaService
{
    private readonly List<Pizza> _pizzas =
    [
        new() { Id = 1, Name = "Buffalo Chicken", Description = "Spicy chicken, hot sauce and blue cheese.", Price = 64.90m },
        new() { Id = 2, Name = "The Baconatorizor", Description = "It has EVERY kind of bacon.", Price = 59.90m },
        new() { Id = 3, Name = "Veggie Delight", Description = "It's like salad, but on a pizza.", Price = 55.90m },
        new() { Id = 4, Name = "Mushroom Lovers", Description = "It has mushrooms. Isn't that obvious?", Price = 54.90m },
        new() { Id = 5, Name = "Classic Pepperoni", Description = "It's the pizza you grew up with.", Price = 52.90m },
        new() { Id = 6, Name = "The Brit", Description = "When in London...", Price = 50.90m }
    ];

    public IEnumerable<Pizza> GetPizzas() => _pizzas;
}