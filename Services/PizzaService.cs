using ContosoPizza.Models;

namespace ContosoPizza.Services;

public class PizzaService
{
    private readonly List<Pizza> _pizzas =
    [
        new Pizza { Id = 1, Name = "Classic Italian", IsGlutenFree = false },
        new Pizza { Id = 2, Name = "Veggie", IsGlutenFree = true }
    ];

    private int _nextId = 3;

    public IReadOnlyList<Pizza> GetAll()
    {
        return _pizzas;
    }

    public Pizza? GetById(int id)
    {
        return _pizzas.FirstOrDefault(pizza => pizza.Id == id);
    }

    public Pizza Create(Pizza pizza)
    {
        pizza.Id = _nextId++;
        _pizzas.Add(pizza);

        return pizza;
    }

    public bool Update(int id, Pizza pizza)
    {
        var existingPizza = GetById(id);

        if (existingPizza is null)
        {
            return false;
        }

        existingPizza.Name = pizza.Name;
        existingPizza.IsGlutenFree = pizza.IsGlutenFree;

        return true;
    }

    public bool Delete(int id)
    {
        var pizza = GetById(id);

        return pizza is not null && _pizzas.Remove(pizza);
    }
}
