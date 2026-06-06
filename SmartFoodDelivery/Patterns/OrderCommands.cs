using SmartFoodDelivery.Models;
using SmartFoodDelivery.Services;

namespace SmartFoodDelivery.Patterns;

public interface ICommand
{
    Task ExecuteAsync();
}

public class CreateOrderCommand : ICommand
{
    private readonly IOrderService _orderService;
    private readonly Order _order;

    public CreateOrderCommand(IOrderService orderService, Order order)
    {
        _orderService = orderService;
        _order = order;
    }

    public async Task ExecuteAsync()
    {
        await _orderService.CreateOrderAsync(_order);
    }
}
