using SmartFoodDelivery.Models;

namespace SmartFoodDelivery.Patterns;

public interface IDeliveryFeeStrategy
{
    decimal CalculateDeliveryFee(Order order);
}

public class StandardDeliveryFeeStrategy : IDeliveryFeeStrategy
{
    public decimal CalculateDeliveryFee(Order order)
    {
        var subtotal = order.ComputeSubtotal();
        return subtotal < 20 ? 3.50m : 2.00m;
    }
}

public class PriorityDeliveryFeeStrategy : IDeliveryFeeStrategy
{
    public decimal CalculateDeliveryFee(Order order)
    {
        return 5.00m;
    }
}
