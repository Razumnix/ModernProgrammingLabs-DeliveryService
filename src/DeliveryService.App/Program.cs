using System.Text;
using DeliveryService.Domain;

Console.OutputEncoding = Encoding.UTF8;

Console.WriteLine("Modern Programming Course");
Console.WriteLine("Laboratory Work 03 - Modern C#");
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

var secondCustomer = new Customer
{
    Id = 2,
    Name = "Olena Shevchenko",
    Phone = "0631234567"
};

Console.WriteLine("\n=== Customers ===");

Console.WriteLine($"Name: {customer.Name}");
Console.WriteLine($"Phone: {customer.Phone}");
Console.WriteLine($"Email: {customer.Email ?? "Not specified"}");

Console.WriteLine($"Name: {secondCustomer.Name}");
Console.WriteLine($"Phone: {secondCustomer.Phone}");
Console.WriteLine($"Email: {secondCustomer.Email ?? "Not specified"}");

var address = new DeliveryAddress(
    "Poltava", "Sobornosti Street", "10", "25");

var sameAddress = new DeliveryAddress(
    "Poltava", "Sobornosti Street", "10", "25");

var privateHouseAddress = new DeliveryAddress(
    "Poltava", "European Street", "20");

Console.WriteLine("\n=== Delivery Addresses ===");

Console.WriteLine($"Address: {address}");
Console.WriteLine($"Private house: {privateHouseAddress}");
Console.WriteLine($"Addresses are equal: {address == sameAddress}");

var courier = new Courier(
    1, "Andrii Kovalenko", "0671234567");

var parcel1 = new Parcel(1, "Books", 2m);
var parcel2 = new Parcel(2, "Clothes", 5m);
var parcel3 = new Parcel(3, "Equipment", 15m);

var order = new DeliveryOrder(1, customer, address);

order.AddParcel(parcel1);
order.AddParcel(parcel2);
order.AddParcel(parcel3);

Console.WriteLine("\n=== Parcel Categories ===");

foreach (var parcel in order.Parcels)
{
    Console.WriteLine(
        $"{parcel.Description}: {parcel.Weight} kg - " +
        parcel.GetParcelCategory());
}

Console.WriteLine($"Total weight: {order.TotalWeight} kg");

Console.WriteLine("\n=== Delivery Methods ===");

IDeliveryMethod method = new StandardDelivery();

Console.WriteLine(
    $"{method.Name}: {order.CalculateDeliveryCost(method):F2} UAH");

method = new ExpressDelivery();

Console.WriteLine(
    $"{method.Name}: {order.CalculateDeliveryCost(method):F2} UAH");

order.SetDeliveryMethod(method);

Console.WriteLine("\n=== Delivery Process ===");

Console.WriteLine($"Status: {order.Status}");
Console.WriteLine(order.GetStatusDescription());

order.AssignCourier(courier);

Console.WriteLine($"Courier: {order.Courier?.Name}");
Console.WriteLine($"Status: {order.Status}");
Console.WriteLine(order.GetStatusDescription());

order.StartDelivery();

Console.WriteLine($"Status: {order.Status}");
Console.WriteLine(order.GetStatusDescription());
Console.WriteLine($"Category: {order.GetDeliveryCategory()}");

order.CompleteDelivery();

Console.WriteLine($"Status: {order.Status}");
Console.WriteLine(order.GetStatusDescription());
Console.WriteLine($"Category: {order.GetDeliveryCategory()}");

Console.WriteLine("\n=== Cancelled Order ===");

var cancelledOrder = new DeliveryOrder(
    2, secondCustomer, privateHouseAddress);

cancelledOrder.Cancel();

Console.WriteLine($"Status: {cancelledOrder.Status}");
Console.WriteLine(cancelledOrder.GetStatusDescription());

Console.WriteLine("\n=== Validation ===");

try
{
    order.Cancel();
}
catch (InvalidOperationException ex)
{
    Console.WriteLine(ex.Message);
}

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
    var invalidParcel = new Parcel(4, "Invalid", -1m);
}
catch (ArgumentException ex)
{
    Console.WriteLine(ex.Message);
}

Console.WriteLine("\nLaboratory Work 03 completed.");