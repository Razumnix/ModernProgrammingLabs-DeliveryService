using DeliveryService.Domain;
using DeliveryService.App.Notifications;
using Microsoft.Extensions.Logging;

namespace DeliveryService.App.Services;

public sealed class DeliveryApplicationService
{
    private readonly ICustomerNotifier _notifier;
    private readonly ILogger<DeliveryApplicationService> _logger;

    public DeliveryApplicationService(
        ICustomerNotifier notifier,
        ILogger<DeliveryApplicationService> logger)
    {
        _notifier = notifier;
        _logger = logger;
    }

    public void CompleteDelivery(DeliveryOrder order)
    {
        _logger.LogInformation(
            "Completing delivery #{OrderId}", order.Id);

        try
        {
            order.CompleteDelivery();
        }
        catch (DomainRuleViolationException ex)
        {
            _logger.LogWarning(
                ex,
                "Cannot complete delivery #{OrderId}. Status: {Status}",
                order.Id,
                order.Status);

            throw;
        }

        _notifier.Notify(
            $"Delivery #{order.Id} has been completed successfully.");

        _logger.LogInformation(
            "Delivery #{OrderId} completed successfully", order.Id);
    }
}