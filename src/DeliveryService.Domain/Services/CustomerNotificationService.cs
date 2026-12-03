namespace DeliveryService.Domain.Services;

public class CustomerNotificationService
{
    public void Handle(
        object? sender,
        DeliveryOrder order)
    {
        Console.WriteLine(
            $"[Notification] Dear {order.Customer.Name}, " +
            $"your delivery #{order.Id} has been completed.");
    }
}