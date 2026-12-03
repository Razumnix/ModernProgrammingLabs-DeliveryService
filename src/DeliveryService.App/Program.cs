using System.Text;
using DeliveryService.Domain;
using DeliveryService.Domain.Services;
using DeliveryService.Domain.Extensions;

Console.OutputEncoding = Encoding.UTF8;

Console.WriteLine("Modern Programming Course");
Console.WriteLine("Laboratory Work 05 - Delegates and Events");
Console.WriteLine("Student: Разумних Вадім Владиславович");
Console.WriteLine("Group: 401-ТК");
Console.WriteLine("Variant: 5");
Console.WriteLine("Domain: Delivery Service");
Console.WriteLine(".NET: 10");

var customer = new Customer
{
    Id = 1,
    Name = "Ivan Petrenko",
    Phone = "0501234567",
    Email = "ivan@example.com"
};

var courier = new Courier(
    1,
    "Andrii Kovalenko",
    "0671111111");

var address = new DeliveryAddress(
    "Poltava",
    "Sobornosti Street",
    "10",
    "25");

var order = new DeliveryOrder(
    1,
    customer,
    address);

order.AddParcel(new Parcel(
    1, "Equipment", 15m));

order.AddParcel(new Parcel(
    2, "Electronics", 10m));

order.SetDeliveryMethod(new StandardDelivery());

Console.WriteLine("\n=== Delivery Order ===");

Console.WriteLine($"Order ID: {order.Id}");
Console.WriteLine($"Customer: {order.Customer.Name}");
Console.WriteLine($"Address: {order.DeliveryAddress}");
Console.WriteLine($"Total weight: {order.TotalWeight} kg");
Console.WriteLine($"Method: {order.DeliveryMethod.Name}");

Console.WriteLine("\n=== Func and Lambda Expressions ===");

decimal regularCost = DeliveryPolicies.CalculateCost(
    order,
    DeliveryPolicies.RegularCost);

decimal discountedCost = DeliveryPolicies.CalculateCost(
    order,
    DeliveryPolicies.DiscountedCost);

decimal priorityCost = DeliveryPolicies.CalculateCost(
    order,
    DeliveryPolicies.PriorityCost);

Console.WriteLine($"Regular cost: {regularCost:F2} UAH");
Console.WriteLine($"Discounted cost: {discountedCost:F2} UAH");
Console.WriteLine($"Priority cost: {priorityCost:F2} UAH");

Console.WriteLine("\n=== Predicate ===");

var lightOrder = new DeliveryOrder(
    2,
    customer,
    address);

lightOrder.AddParcel(new Parcel(
    3, "Documents", 2m));

lightOrder.SetDeliveryMethod(new ExpressDelivery());

Console.WriteLine(
    $"Order #{order.Id} is heavy: " +
    $"{DeliveryPolicies.IsHeavy(order)}");

Console.WriteLine(
    $"Order #{lightOrder.Id} is heavy: " +
    $"{DeliveryPolicies.IsHeavy(lightOrder)}");

Console.WriteLine("\n=== Event Subscribers ===");

var notificationService =
    new CustomerNotificationService();

var loggingService =
    new LoggingService();

order.DeliveryCompleted += notificationService.Handle;
order.DeliveryCompleted += loggingService.Handle;

Console.WriteLine("Two subscribers registered.");

Console.WriteLine("\n=== Action Logger and Events ===");

order.AssignCourier(courier);
order.StartDelivery();
order.CompleteDelivery();

Console.WriteLine($"Final status: {order.Status}");

order.DeliveryCompleted -= notificationService.Handle;
order.DeliveryCompleted -= loggingService.Handle;

Console.WriteLine("\nSubscribers unsubscribed.");

Console.WriteLine("\n=== Extension Methods ===");

Console.WriteLine(
    $"Order #{order.Id} is heavy: {order.IsHeavy()}");

Console.WriteLine(
    $"Order #{lightOrder.Id} is heavy: {lightOrder.IsHeavy()}");

Console.WriteLine(order.GetSummary());
Console.WriteLine(lightOrder.GetSummary());

Console.WriteLine("\n=== C# 14 Extension Blocks ===");

Console.WriteLine(
    $"Order #{order.Id} is express: {order.IsExpress()}");

Console.WriteLine(
    $"Order #{lightOrder.Id} is express: {lightOrder.IsExpress()}");

Console.WriteLine(
    $"Order #{order.Id} is delivered: {order.IsDelivered()}");

Console.WriteLine(
    $"Order #{lightOrder.Id} is delivered: {lightOrder.IsDelivered()}");

Console.WriteLine("\nLaboratory Work 05 completed.");