using PizzaShopW03.Models;

namespace PizzaShopW03.State;

public class OrderState
{
    private readonly List<OrderItem> _items = new();
    private readonly List<Order> _pastOrders = new();

    public event Action? OnChange;

    public IReadOnlyList<OrderItem> Items => _items;
    public IReadOnlyList<Order> PastOrders => _pastOrders;

    public bool HasItems => _items.Count > 0;

    public decimal Total => _items.Sum(i => i.TotalPrice);

    public void AddPizza(Pizza pizza)
    {
        var existing = _items.FirstOrDefault(i => i.PizzaId == pizza.Id);
        if (existing is null)
        {
            _items.Add(new OrderItem { PizzaId = pizza.Id, Pizza = pizza, Quantity = 1 });
        }
        else
        {
            existing.Quantity++;
        }

        Notify();
    }

    public void RemoveItem(OrderItem item)
    {
        _items.Remove(item);
        Notify();
    }

    public void Clear()
    {
        _items.Clear();
        Notify();
    }

    public void Checkout()
    {
        if (_items.Count == 0) return;

        var order = new Order
        {
            CreatedUtc = DateTime.UtcNow,
            Items = _items.Select(i => new OrderItem
            {
                PizzaId = i.PizzaId,
                Pizza = i.Pizza,
                Quantity = i.Quantity
            }).ToList()
        };

        _pastOrders.Insert(0, order);
        _items.Clear();
        Notify();
    }

    private void Notify() => OnChange?.Invoke();
}