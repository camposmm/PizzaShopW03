using PizzaShopW03.Models;

namespace PizzaShopW03.Services;

public class PizzaService
{
    private readonly List<Pizza> _pizzas =
    [
        new Pizza { Id = 1, Name = "Buffalo Chicken", Description = "Spicy buffalo sauce, chicken, onions, and mozzarella.", Price = 39.90m, ImageName = "buffalo-chicken.jpg" },
        new Pizza { Id = 2, Name = "Baconatorizor", Description = "Bacon, extra cheese, and a smoky BBQ drizzle.", Price = 42.50m, ImageName = "baconatorizor.jpg" },
        new Pizza { Id = 3, Name = "Veggie Delight", Description = "Bell peppers, olives, onions, mushrooms, and tomatoes.", Price = 36.00m, ImageName = "veggie-delight.jpg", IsVegetarian = true },
        new Pizza { Id = 4, Name = "Mushroom Lovers", Description = "Loaded with mushrooms and creamy garlic sauce.", Price = 37.50m, ImageName = "mushroom-lovers.jpg", IsVegetarian = true },
        new Pizza { Id = 5, Name = "Classic Pepperoni", Description = "A classic: pepperoni, mozzarella, and tomato sauce.", Price = 38.90m, ImageName = "classic-pepperoni.jpg" },
        new Pizza { Id = 6, Name = "The Brit", Description = "Cheddar, ham, and a subtle mustard sauce (a UK twist).", Price = 41.00m, ImageName = "the-brit.jpg" },
    ];

    public IReadOnlyList<Pizza> GetPizzas() => _pizzas;

    public Pizza? GetPizza(int id) => _pizzas.FirstOrDefault(p => p.Id == id);
}