using SmartFoodDelivery.Models;

namespace SmartFoodDelivery.Patterns;

public interface IOrderNotification : IOrderObserver
{
}

public class EmailNotification : IOrderNotification
{
    public Task NotifyAsync(Order order)
    {
        // Simulate a notification workflow.
        Console.WriteLine($"Notification: Order {order.Id} status changed to {order.Status}.");
        return Task.CompletedTask;
    }
}

public class SmsNotification : IOrderNotification
{
    public Task NotifyAsync(Order order)
    {
        Console.WriteLine($"SMS: Your order {order.Id} is now {order.Status}.");
        return Task.CompletedTask;
    }
}
