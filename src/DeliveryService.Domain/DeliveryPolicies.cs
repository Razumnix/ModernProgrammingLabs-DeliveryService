namespace DeliveryService.Domain.Services;

public static class DeliveryPolicies
{
    public static Func<DeliveryOrder, decimal> RegularCost { get; }
        = order => order.CalculateDeliveryCost(
            order.DeliveryMethod);

    public static Func<DeliveryOrder, decimal> DiscountedCost { get; }
        = order => order.CalculateDeliveryCost(
            order.DeliveryMethod) * 0.9m;

    public static Func<DeliveryOrder, decimal> PriorityCost { get; }
        = order => order.CalculateDeliveryCost(
            order.DeliveryMethod) * 1.2m;

    public static Predicate<DeliveryOrder> IsHeavy { get; }
        = order => order.TotalWeight > 20m;

    public static decimal CalculateCost(
        DeliveryOrder order,
        Func<DeliveryOrder, decimal> calculator)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(calculator);

        return calculator(order);
    }
}