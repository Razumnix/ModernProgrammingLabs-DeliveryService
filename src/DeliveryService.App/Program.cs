using System.Text;
using DeliveryService.Domain;

Console.OutputEncoding = Encoding.UTF8;

Console.WriteLine("Modern Programming Course");
Console.WriteLine("Laboratory Work 06 - Exceptions and Validation");
Console.WriteLine("Student: Разумних Вадім Владиславович");
Console.WriteLine("Group: 401-ТК");
Console.WriteLine("Variant: 5");
Console.WriteLine("Domain: Delivery Service");
Console.WriteLine($".NET: {Environment.Version.Major}");

var customer = new Customer
{
    Id = 1,
    Name = "Ivan Petrenko",
    Phone = "0501234567",
    Email = "ivan@example.com"
};

var address = new DeliveryAddress(
    "Poltava",
    "Sobornosti Street",
    "10",
    "25");

Console.WriteLine("\n=== 1. Input Validation ===");

string[] weightInputs = ["5", "abc", "-3", "0", "15"];

foreach (var input in weightInputs)
{
    if (decimal.TryParse(input, out decimal weight)
        && weight > 0)
    {
        Console.WriteLine(
            $"Input '{input}': valid weight ({weight} kg)");
    }
    else
    {
        Console.WriteLine(
            $"Input '{input}': invalid weight");
    }
}

Console.WriteLine("\n=== 2. Argument Exceptions ===");

CheckException("Invalid parcel ID", () =>
{
    _ = new Parcel(0, "Books", 5m);
});

CheckException("Empty description", () =>
{
    _ = new Parcel(1, "", 5m);
});

CheckException("Negative weight", () =>
{
    _ = new Parcel(1, "Books", -5m);
});

CheckException("Invalid order ID", () =>
{
    _ = new DeliveryOrder(0, customer, address);
});

CheckException("Null customer", () =>
{
    _ = new DeliveryOrder(1, null!, address);
});

CheckException("Null delivery address", () =>
{
    _ = new DeliveryOrder(1, customer, null!);
});

Console.WriteLine("\n=== 3. Domain Rules ===");

var order = new DeliveryOrder(1, customer, address);

order.AddParcel(new Parcel(1, "Books", 5m));
order.AddParcel(new Parcel(2, "Clothes", 3m));

Console.WriteLine($"Order ID: {order.Id}");
Console.WriteLine($"Initial status: {order.Status}");
Console.WriteLine($"Total weight: {order.TotalWeight} kg");

int initialCount = order.Parcels.Count;
decimal initialWeight = order.TotalWeight;

CheckException("Duplicate parcel", () =>
{
    order.AddParcel(new Parcel(1, "Duplicate", 10m));
});

Console.WriteLine(
    $"Parcel count unchanged: " +
    $"{order.Parcels.Count == initialCount}");

Console.WriteLine(
    $"Total weight unchanged: " +
    $"{order.TotalWeight == initialWeight}");

CheckException("Start without courier", () =>
{
    order.StartDelivery();
});

Console.WriteLine(
    $"Status unchanged: " +
    $"{order.Status == DeliveryStatus.Created}");

Console.WriteLine("\n=== 4. Event Safety ===");

int eventCount = 0;

order.DeliveryCompleted += (_, completedOrder) =>
{
    eventCount++;

    Console.WriteLine(
        $"[Event] Order #{completedOrder.Id} completed.");
};

CheckException("Complete before delivery starts", () =>
{
    order.CompleteDelivery();
});

Console.WriteLine($"Events after failed operation: {eventCount}");

var courier = new Courier(
    1,
    "Andrii Kovalenko",
    "0671234567");

order.AssignCourier(courier);

CheckException("Add parcel after courier assignment", () =>
{
    order.AddParcel(new Parcel(3, "Documents", 1m));
});

CheckException("Change delivery method", () =>
{
    order.SetDeliveryMethod(new ExpressDelivery());
});

order.StartDelivery();
order.CompleteDelivery();

Console.WriteLine($"Final status: {order.Status}");
Console.WriteLine($"Events after successful delivery: {eventCount}");

CheckException("Complete delivery twice", () =>
{
    order.CompleteDelivery();
});

CheckException("Cancel delivered order", () =>
{
    order.Cancel();
});

Console.WriteLine(
    $"Status remains delivered: " +
    $"{order.Status == DeliveryStatus.Delivered}");

Console.WriteLine($"Final event count: {eventCount}");

Console.WriteLine("\n=== 5. Empty Order Validation ===");

var emptyOrder = new DeliveryOrder(
    2, customer, address);

CheckException("Calculate cost of empty order", () =>
{
    emptyOrder.CalculateDeliveryCost(
        new StandardDelivery());
});

emptyOrder.AssignCourier(courier);

CheckException("Start empty delivery", () =>
{
    emptyOrder.StartDelivery();
});

Console.WriteLine(
    $"Empty order status: {emptyOrder.Status}");

Console.WriteLine("\n=== 6. Cancelled Order Validation ===");

var cancelledOrder = new DeliveryOrder(
    3, customer, address);

cancelledOrder.Cancel();

CheckException("Assign courier to cancelled order", () =>
{
    cancelledOrder.AssignCourier(courier);
});

CheckException("Cancel order twice", () =>
{
    cancelledOrder.Cancel();
});

Console.WriteLine(
    $"Cancelled order status: {cancelledOrder.Status}");

Console.WriteLine("\nLaboratory Work 06 completed.");

static void CheckException(string testName, Action action)
{
    try
    {
        action();

        Console.WriteLine(
            $"[FAIL] {testName}: exception was expected.");
    }
    catch (DomainRuleViolationException ex)
    {
        Console.WriteLine(
            $"[PASS] {testName}: {ex.Message}");
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine(
            $"[PASS] {testName}: {ex.GetType().Name}");
    }
}