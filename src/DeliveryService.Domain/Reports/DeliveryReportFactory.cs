namespace DeliveryService.Domain.Reports;

public static class DeliveryReportFactory
{
    public static DeliveryReport Create(
        DeliveryOrder order)
    {
        ArgumentNullException.ThrowIfNull(order);

        return new DeliveryReport(
            order.Id,
            order.Customer.Name,
            order.Status.ToString(),
            order.Parcels.Count,
            order.TotalWeight,
            order.CalculateDeliveryCost(
                order.DeliveryMethod));
    }

    public static List<DeliveryReport> CreateReports(
        IEnumerable<DeliveryOrder> orders)
    {
        ArgumentNullException.ThrowIfNull(orders);

        return orders
            .Select(Create)
            .ToList();
    }
}