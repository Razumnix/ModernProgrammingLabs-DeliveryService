namespace DeliveryService.Domain;

public class StandardDelivery : IDeliveryMethod
{
    public string Name => "Standard Delivery";

    public decimal CalculateCost(decimal weight)
    {
        if (weight <= 0)
            throw new ArgumentException(
                "Weight must be greater than zero.");

        return 50m + weight * 10m;
    }
}