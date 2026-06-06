using SmartFoodDelivery.Models;

namespace SmartFoodDelivery.Patterns;

public class OrderBuilder
{
    private readonly Order _order = new();

    public OrderBuilder ForCustomer(string name, string address)
    {
        _order.CustomerName = name;
        _order.CustomerAddress = address;
        return this;
    }

    public OrderBuilder WithDriver(Driver? driver)
    {
        if (driver is not null)
        {
            _order.DriverId = driver.Id;
            _order.Driver = driver;
        }

        return this;
    }

    public OrderBuilder AddItem(MenuItem menuItem, int quantity)
    {
        _order.AddItem(menuItem, quantity);
        return this;
    }

    public Order Build()
    {
        if (string.IsNullOrWhiteSpace(_order.CustomerName))
        {
            throw new InvalidOperationException("Customer name is required.");
        }

        if (!_order.Items.Any())
        {
            throw new InvalidOperationException("At least one order item is required.");
        }

        return _order;
    }
}

public static class MenuItemFactory
{
    public static MenuItem Create(string name, string description, decimal price, string category)
    {
        return new MenuItem(name, description, price, category);
    }
}
