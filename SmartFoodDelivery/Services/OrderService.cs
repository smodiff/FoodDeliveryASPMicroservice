using Microsoft.EntityFrameworkCore;
using SmartFoodDelivery.Data;
using SmartFoodDelivery.Models;
using SmartFoodDelivery.Patterns;

namespace SmartFoodDelivery.Services;

public class OrderService : IOrderService
{
    private readonly ApplicationDbContext _dbContext;
    private readonly IDeliveryFeeStrategy _deliveryFeeStrategy;
    private readonly OrderSubject _orderSubject;
    private readonly IOrderNotification _notification;

    public OrderService(
        ApplicationDbContext dbContext,
        IDeliveryFeeStrategy deliveryFeeStrategy,
        OrderSubject orderSubject,
        IOrderNotification notification)
    {
        _dbContext = dbContext;
        _deliveryFeeStrategy = deliveryFeeStrategy;
        _orderSubject = orderSubject;
        _notification = notification;
        _orderSubject.Subscribe(_notification);
    }

    public async Task<List<Order>> GetOrdersAsync()
    {
        return await _dbContext.Orders
            .Include(o => o.Items)
                .ThenInclude(i => i.MenuItem)
            .Include(o => o.Driver)
            .AsNoTracking()
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();
    }

    public async Task<Order?> GetOrderAsync(int id)
    {
        return await _dbContext.Orders
            .Include(o => o.Items)
                .ThenInclude(i => i.MenuItem)
            .Include(o => o.Driver)
            .FirstOrDefaultAsync(o => o.Id == id);
    }

    public async Task CreateOrderAsync(Order order)
    {
        if (!order.Items.Any())
        {
            throw new InvalidOperationException("An order must include at least one menu item.");
        }

        var fee = _deliveryFeeStrategy.CalculateDeliveryFee(order);
        order.RecalculateTotal(fee);

        await _dbContext.Orders.AddAsync(order);
        await _dbContext.SaveChangesAsync();
    }

    public async Task UpdateOrderAsync(Order order)
    {
        _dbContext.Orders.Update(order);
        await _dbContext.SaveChangesAsync();
    }

    public async Task DeleteOrderAsync(int id)
    {
        var order = await _dbContext.Orders.FindAsync(id);
        if (order is null)
        {
            return;
        }

        _dbContext.Orders.Remove(order);
        await _dbContext.SaveChangesAsync();
    }

    public async Task UpdateOrderStatusAsync(int id, OrderStatus status)
    {
        var order = await _dbContext.Orders.FindAsync(id);
        if (order is null)
        {
            throw new InvalidOperationException($"Order {id} not found.");
        }

        order.SetStatus(status);
        await _dbContext.SaveChangesAsync();
        await _orderSubject.NotifyAsync(order);
    }

    public async Task AssignDriverAsync(int orderId, int? driverId)
    {
        var order = await _dbContext.Orders.FindAsync(orderId);
        if (order is null)
        {
            throw new InvalidOperationException($"Order {orderId} not found.");
        }

        if (driverId.HasValue)
        {
            var driver = await _dbContext.Drivers.FindAsync(driverId.Value);
            if (driver is null)
            {
                throw new InvalidOperationException($"Driver {driverId} not found.");
            }

            order.DriverId = driverId;
        }
        else
        {
            order.DriverId = null;
        }

        await _dbContext.SaveChangesAsync();
    }
}
