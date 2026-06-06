using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartFoodDelivery.Models;

public abstract class Person
{
    [Key]
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;

    protected Person(string name, string email, string phone)
    {
        Name = name;
        Email = email;
        Phone = phone;
    }
}

public class Customer : Person
{
    public string Address { get; set; } = string.Empty;

    protected Customer() : base(string.Empty, string.Empty, string.Empty)
    {
    }

    public Customer(string name, string email, string phone, string address)
        : base(name, email, phone)
    {
        Address = address;
    }
}

public class Driver : Person
{
    public string Vehicle { get; set; } = string.Empty;
    public bool IsAvailable { get; set; } = true;

    public Driver() : base(string.Empty, string.Empty, string.Empty)
    {
    }

    public Driver(string name, string email, string phone, string vehicle)
        : base(name, email, phone)
    {
        Vehicle = vehicle;
    }
}

public class MenuItem
{
    [Key]
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    [Required]
    public decimal Price { get; set; }

    public string Category { get; set; } = string.Empty;

    public MenuItem()
    {
    }

    public MenuItem(string name, string description, decimal price, string category)
    {
        Name = name;
        Description = description;
        Price = price;
        Category = category;
    }
}

public class OrderItem
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int OrderId { get; set; }
    public Order? Order { get; set; }

    [Required]
    public int MenuItemId { get; set; }
    public MenuItem? MenuItem { get; set; }

    [Required]
    public int Quantity { get; set; }

    [Required]
    public decimal Price { get; set; }

    [NotMapped]
    public decimal Total => Price * Quantity;
}

public enum OrderStatus
{
    Pending,
    Ready,
    OutForDelivery,
    Delivered,
    Cancelled
}

public class Order
{
    [Key]
    public int Id { get; set; }

    [Required]
    public string CustomerName { get; set; } = string.Empty;

    public string CustomerAddress { get; set; } = string.Empty;

    [Required]
    public OrderStatus Status { get; private set; } = OrderStatus.Pending;

    public int? DriverId { get; set; }
    public Driver? Driver { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public decimal DeliveryFee { get; set; }
    public decimal TotalAmount { get; set; }

    public List<OrderItem> Items { get; set; } = new();

    public void AddItem(MenuItem menuItem, int quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentException("Quantity must be positive.", nameof(quantity));
        }

        Items.Add(new OrderItem
        {
            MenuItemId = menuItem.Id,
            MenuItem = menuItem,
            Quantity = quantity,
            Price = menuItem.Price
        });
    }

    public void SetStatus(OrderStatus newStatus)
    {
        Status = newStatus;
    }

    public decimal ComputeSubtotal()
    {
        return Items.Sum(item => item.Total);
    }

    public void RecalculateTotal(decimal fee)
    {
        DeliveryFee = fee;
        TotalAmount = ComputeSubtotal() + fee;
    }
}
