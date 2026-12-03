namespace DeliveryService.App.Notifications;

public interface ICustomerNotifier
{
    void Notify(string message);
}