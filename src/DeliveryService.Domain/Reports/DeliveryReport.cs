namespace DeliveryService.Domain.Reports;

public sealed record DeliveryReport(
    int DeliveryId,
    string CustomerName,
    string Status,
    int ParcelsCount,
    decimal TotalWeight,
    decimal Cost);