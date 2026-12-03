namespace DeliveryService.App.Notifications;

public sealed class ConsoleCustomerNotifier : ICustomerNotifier
{
    public void Notify(string message)
    {
        Console.WriteLine(message);
    }
}