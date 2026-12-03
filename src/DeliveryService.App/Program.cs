using System.Text;
using DeliveryService.Domain;
using DeliveryService.Domain.Data;

Console.OutputEncoding = Encoding.UTF8;

Console.WriteLine("Modern Programming Course");
Console.WriteLine("Laboratory Work 04 - Collections, Generics and LINQ");
Console.WriteLine("Student: Разумних Вадім Владиславович");
Console.WriteLine("Group: 401-ТК");
Console.WriteLine("Variant: 5");
Console.WriteLine("Domain: Delivery Service");
Console.WriteLine(".NET: 10");

var repository = TestData.CreateOrders();

var orders = repository.GetAll();

Console.WriteLine("\n=== Test Data ===");
Console.WriteLine($"Total orders: {orders.Count}");

Console.WriteLine("\n=== All Delivery Orders ===");

foreach (var order in orders)
{
    Console.WriteLine(
        $"Order #{order.Id} | " +
        $"Customer: {order.Customer.Name} | " +
        $"Weight: {order.TotalWeight} kg | " +
        $"Status: {order.Status} | " +
        $"Method: {order.DeliveryMethod.Name} | " +
        $"Cost: {order.CalculateDeliveryCost(order.DeliveryMethod):F2} UAH");
}

Console.WriteLine("\n=== Repository Test ===");

var testOrder = new DeliveryOrder(
    21,
    new Customer
    {
        Id = 6,
        Name = "Test Customer",
        Phone = "0500000000"
    },
    new DeliveryAddress("Poltava", "Test Street", "1"));

repository.Add(testOrder);

Console.WriteLine($"After Add: {repository.GetAll().Count}");

bool removed = repository.Remove(testOrder);

Console.WriteLine($"Removed: {removed}");
Console.WriteLine($"After Remove: {repository.GetAll().Count}");

Console.WriteLine("\nTest data created successfully.");