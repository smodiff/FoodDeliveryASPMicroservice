namespace SmartFoodDelivery.Models;

public class OrderCreateViewModel
{
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerAddress { get; set; } = string.Empty;
    public int? DriverId { get; set; }
    public List<MenuItem> MenuItems { get; set; } = new();
    public List<Driver> Drivers { get; set; } = new();
    public List<int> SelectedMenuItemIds { get; set; } = new();
}

public class OrderEditViewModel
{
    public int Id { get; set; }
    public OrderStatus Status { get; set; }
    public int? DriverId { get; set; }
    public List<Driver> Drivers { get; set; } = new();
}
