namespace DeliveryService.Domain.Services;

public class LoggingService
{
    public void Handle(
        object? sender,
        DeliveryOrder order)
    {
        Console.WriteLine(
            $"[Event Log] Delivery #{order.Id} completed. " +
            $"Status: {order.Status}. " +
            $"Weight: {order.TotalWeight} kg.");
    }
}