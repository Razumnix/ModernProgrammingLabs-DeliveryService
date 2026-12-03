namespace DeliveryService.Domain;

public enum DeliveryStatus
{
    Created,
    CourierAssigned,
    InTransit,
    Delivered,
    Cancelled
}