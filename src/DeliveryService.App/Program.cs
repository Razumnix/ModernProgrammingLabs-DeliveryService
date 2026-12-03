using System.Text;
using DeliveryService.Domain;

Console.OutputEncoding = Encoding.UTF8;

Console.WriteLine("Modern Programming Course");
Console.WriteLine("Laboratory Work 02 - OOP");
Console.WriteLine("Student: Разумних Вадім Владиславович");
Console.WriteLine("Group: 401-ТК");
Console.WriteLine("Variant: 5");
Console.WriteLine("Domain: Delivery Service");
Console.WriteLine(".NET: 10");
Console.WriteLine();

var customer = new Customer(
    1, "Ivan Petrenko", "0501234567");

var courier = new Courier(
    1, "Andrii Kovalenko", "0671234567");

var parcel1 = new Parcel(1, "Books", 2.5m);
var parcel2 = new Parcel(2, "Clothes", 1.5m);

var order = new DeliveryOrder(
    1, customer, "Poltava, Sobornosti Street, 10");

order.AddParcel(parcel1);
order.AddParcel(parcel2);

Console.WriteLine("=== Delivery Order ===");
Console.WriteLine($"Order ID: {order.Id}");
Console.WriteLine($"Customer: {order.Customer.Name}");
Console.WriteLine($"Address: {order.DeliveryAddress}");
Console.WriteLine($"Status: {order.Status}");

Console.WriteLine("\n=== Parcels ===");

foreach (var parcel in order.Parcels)
{
    Console.WriteLine(
        $"{parcel.Description}: {parcel.Weight} kg");
}

Console.WriteLine($"Total weight: {order.TotalWeight} kg");

Console.WriteLine("\n=== Delivery Methods ===");

IDeliveryMethod method = new StandardDelivery();

Console.WriteLine(
    $"{method.Name}: {order.CalculateDeliveryCost(method):F2} UAH");

method = new ExpressDelivery();

Console.WriteLine(
    $"{method.Name}: {order.CalculateDeliveryCost(method):F2} UAH");

Console.WriteLine("\n=== Delivery Process ===");

order.AssignCourier(courier);
Console.WriteLine($"Courier: {order.Courier?.Name}");

order.StartDelivery();
Console.WriteLine($"Status: {order.Status}");

order.CompleteDelivery();
Console.WriteLine($"Status: {order.Status}");

Console.WriteLine("\n=== Validation ===");

try
{
    order.Cancel();
}
catch (InvalidOperationException ex)
{
    Console.WriteLine(ex.Message);
}

var cancelledOrder = new DeliveryOrder(
    2, customer, "Poltava, European Street, 20");

cancelledOrder.Cancel();

Console.WriteLine(
    $"Second order status: {cancelledOrder.Status}");

try
{
    cancelledOrder.AssignCourier(courier);
}
catch (InvalidOperationException ex)
{
    Console.WriteLine(ex.Message);
}

try
{
    var invalidParcel = new Parcel(3, "Invalid parcel", -1m);
}
catch (ArgumentException ex)
{
    Console.WriteLine(ex.Message);
}

Console.WriteLine("\nLaboratory Work 02 completed.");