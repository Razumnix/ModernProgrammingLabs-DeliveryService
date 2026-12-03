namespace DeliveryService.Domain.Extensions;

public static class DeliveryExtensionsModern
{
    extension(DeliveryOrder order)
    {
        public bool IsExpress()
            => order.DeliveryMethod is ExpressDelivery;

        public bool IsDelivered()
            => order.Status == DeliveryStatus.Delivered;
    }
}