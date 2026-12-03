namespace DeliveryService.Domain.Services;

public static class DeliveryStatistics
{
    public static void PrintStatistics(
        IEnumerable<DeliveryOrder> orders)
    {
        var orderList = orders.ToList();

        // 1. Active deliveries
        Console.WriteLine("\n=== 1. Active Deliveries ===");

        var activeDeliveries = orderList
            .Where(o => o.Status is DeliveryStatus.Created
                or DeliveryStatus.CourierAssigned
                or DeliveryStatus.InTransit)
            .ToList();

        foreach (var order in activeDeliveries)
        {
            Console.WriteLine(
                $"Order #{order.Id}: {order.Status}");
        }

        Console.WriteLine($"Total: {activeDeliveries.Count}");

        // 2. Top 5 heaviest delivery orders
        Console.WriteLine("\n=== 2. Top 5 Heaviest Orders ===");

        var heaviestOrders = orderList
            .OrderByDescending(o => o.TotalWeight)
            .ThenBy(o => o.Id)
            .Take(5);

        foreach (var order in heaviestOrders)
        {
            Console.WriteLine(
                $"Order #{order.Id}: {order.TotalWeight} kg");
        }

        // 3. Total weight of all parcels
        Console.WriteLine("\n=== 3. Total Parcel Weight ===");

        var totalWeight = orderList
            .SelectMany(o => o.Parcels)
            .Sum(p => p.Weight);

        Console.WriteLine($"Total weight: {totalWeight} kg");

        // 4. Average delivery cost
        Console.WriteLine("\n=== 4. Average Delivery Cost ===");

        var averageCost = orderList
            .Select(o => o.CalculateDeliveryCost(o.DeliveryMethod))
            .DefaultIfEmpty(0m)
            .Average();

        Console.WriteLine($"Average cost: {averageCost:F2} UAH");

        // 5. Delivery count for each courier
        Console.WriteLine("\n=== 5. Deliveries per Courier ===");

        var courierDeliveries = orderList
            .Where(o => o.Courier is not null)
            .GroupBy(o => o.Courier!.Id)
            .Select(g => new
            {
                CourierId = g.Key,
                Name = g.First().Courier!.Name,
                Count = g.Count()
            })
            .OrderBy(x => x.CourierId);

        foreach (var courier in courierDeliveries)
        {
            Console.WriteLine(
                $"{courier.Name}: {courier.Count} deliveries");
        }

        // 6. All parcels using SelectMany
        Console.WriteLine("\n=== 6. All Parcels ===");

        var allParcels = orderList
            .SelectMany(o => o.Parcels)
            .ToList();

        foreach (var parcel in allParcels)
        {
            Console.WriteLine(
                $"Parcel #{parcel.Id}: " +
                $"{parcel.Description}, {parcel.Weight} kg");
        }

        Console.WriteLine($"Total parcels: {allParcels.Count}");

        // 7. Top 3 couriers by completed deliveries
        Console.WriteLine("\n=== 7. Top 3 Couriers ===");

        var topCouriers = orderList
            .Where(o => o.Status == DeliveryStatus.Delivered
                && o.Courier is not null)
            .GroupBy(o => o.Courier!.Id)
            .Select(g => new
            {
                CourierId = g.Key,
                Name = g.First().Courier!.Name,
                Completed = g.Count()
            })
            .OrderByDescending(x => x.Completed)
            .ThenBy(x => x.CourierId)
            .Take(3);

        foreach (var courier in topCouriers)
        {
            Console.WriteLine(
                $"{courier.Name}: {courier.Completed} completed");
        }

        // 8. Customers with more than 3 deliveries
        Console.WriteLine("\n=== 8. Frequent Customers ===");

        var frequentCustomers = orderList
            .GroupBy(o => o.Customer.Id)
            .Where(g => g.Count() > 3)
            .Select(g => new
            {
                Name = g.First().Customer.Name,
                Count = g.Count()
            })
            .OrderByDescending(x => x.Count);

        foreach (var customer in frequentCustomers)
        {
            Console.WriteLine(
                $"{customer.Name}: {customer.Count} deliveries");
        }

        // 9. Check for parcels heavier than 20 kg
        Console.WriteLine("\n=== 9. Heavy Parcel Check ===");

        bool hasHeavyParcel = orderList
            .SelectMany(o => o.Parcels)
            .Any(p => p.Weight > 20m);

        Console.WriteLine(
            $"Parcel heavier than 20 kg exists: {hasHeavyParcel}");

        // 10. Dictionary: CourierId -> CompletedDeliveriesCount
        Console.WriteLine("\n=== 10. Completed Deliveries Dictionary ===");

        Dictionary<int, int> completedDeliveries = orderList
            .Where(o => o.Courier is not null)
            .GroupBy(o => o.Courier!.Id)
            .ToDictionary(
                g => g.Key,
                g => g.Count(o =>
                    o.Status == DeliveryStatus.Delivered));

        foreach (var entry in completedDeliveries)
        {
            Console.WriteLine(
                $"Courier ID: {entry.Key} | Completed: {entry.Value}");
        }
    }
}