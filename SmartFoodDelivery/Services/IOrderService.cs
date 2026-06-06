using SmartFoodDelivery.Models;

namespace SmartFoodDelivery.Services;

public interface IOrderService
{
    Task<List<Order>> GetOrdersAsync();
    Task<Order?> GetOrderAsync(int id);
    Task CreateOrderAsync(Order order);
    Task UpdateOrderAsync(Order order);
    Task DeleteOrderAsync(int id);
    Task UpdateOrderStatusAsync(int id, OrderStatus status);
    Task AssignDriverAsync(int orderId, int? driverId);
}
