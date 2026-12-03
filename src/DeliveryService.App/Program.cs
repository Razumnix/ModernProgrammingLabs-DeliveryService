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

var courier = new Courier(
    1, "Andrii Kovalenko", "0671234567");

var address = new DeliveryAddress(
    "Poltava", "Sobornosti Street", "10", "25");

var sameAddress = new DeliveryAddress(
    "Poltava", "Sobornosti Street", "10", "25");

var privateHouseAddress = new DeliveryAddress(
    "Poltava", "European Street", "20");

Console.WriteLine("\n=== Customers ===");

Console.WriteLine($"Name: {customer.Name}");
Console.WriteLine($"Phone: {customer.Phone}");
Console.WriteLine($"Email: {customer.Email ?? "Not specified"}");

Console.WriteLine();

Console.WriteLine($"Name: {secondCustomer.Name}");
Console.WriteLine($"Phone: {secondCustomer.Phone}");
Console.WriteLine($"Email: {secondCustomer.Email ?? "Not specified"}");

Console.WriteLine("\n=== Delivery Addresses ===");

Console.WriteLine($"Address: {address}");
Console.WriteLine($"Private house: {privateHouseAddress}");
Console.WriteLine($"Addresses are equal: {address == sameAddress}");

var order = new DeliveryOrder(1, customer, address);

order.AddParcel(new Parcel(1, "Books", 2.5m));
order.AddParcel(new Parcel(2, "Clothes", 1.5m));

Console.WriteLine("\n=== Delivery Order ===");

Console.WriteLine($"Order ID: {order.Id}");
Console.WriteLine($"Customer: {order.Customer.Name}");
Console.WriteLine($"Address: {order.DeliveryAddress}");
Console.WriteLine($"Total weight: {order.TotalWeight} kg");
Console.WriteLine($"Status: {order.Status}");

IDeliveryMethod method = new StandardDelivery();

Console.WriteLine(
    $"{method.Name}: {order.CalculateDeliveryCost(method):F2} UAH");

method = new ExpressDelivery();

Console.WriteLine(
    $"{method.Name}: {order.CalculateDeliveryCost(method):F2} UAH");

order.AssignCourier(courier);
order.StartDelivery();
order.CompleteDelivery();

Console.WriteLine($"Final status: {order.Status}");