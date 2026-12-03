namespace DeliveryService.Domain;

public class ExpressDelivery : IDeliveryMethod
{
    public string Name => "Express Delivery";

    public decimal CalculateCost(decimal weight)
    {
        if (weight <= 0)
            throw new ArgumentException(
                "Weight must be greater than zero.");

        return 100m + weight * 20m;
    }
}