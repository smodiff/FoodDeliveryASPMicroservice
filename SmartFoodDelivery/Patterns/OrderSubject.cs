using SmartFoodDelivery.Models;

namespace SmartFoodDelivery.Patterns;

public interface IOrderObserver
{
    Task NotifyAsync(Order order);
}

public class OrderSubject
{
    private readonly List<IOrderObserver> _observers = new();

    public void Subscribe(IOrderObserver observer)
    {
        if (!_observers.Contains(observer))
        {
            _observers.Add(observer);
        }
    }

    public void Unsubscribe(IOrderObserver observer)
    {
        _observers.Remove(observer);
    }

    public async Task NotifyAsync(Order order)
    {
        foreach (var observer in _observers)
        {
            await observer.NotifyAsync(order);
        }
    }
}
