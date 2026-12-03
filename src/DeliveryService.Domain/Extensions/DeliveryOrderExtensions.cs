namespace DeliveryService.Domain.Extensions;

public static class DeliveryOrderExtensions
{
    public static bool IsHeavy(this DeliveryOrder order)
    {
        ArgumentNullException.ThrowIfNull(order);

        return order.TotalWeight > 20m;
    }

    public static string GetSummary(this DeliveryOrder order)
    {
        ArgumentNullException.ThrowIfNull(order);

        return $"Order #{order.Id} | " +
               $"Customer: {order.Customer.Name} | " +
               $"Weight: {order.TotalWeight} kg | " +
               $"Status: {order.Status}";
    }
}