namespace DeliveryService.App.Notifications;

public sealed class InMemoryCustomerNotifier : ICustomerNotifier
{
    private readonly List<string> _messages = [];

    public IReadOnlyList<string> Messages => _messages;

    public void Notify(string message)
    {
        _messages.Add(message);
    }
}