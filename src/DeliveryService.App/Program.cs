using DeliveryService.Domain;
using DeliveryService.App.Notifications;
using DeliveryService.App.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("Modern Programming Course");
Console.WriteLine("Laboratory Work 10 - SOLID, DI and Logging");
Console.WriteLine("Student: Разумних Вадім Владиславович");
Console.WriteLine("Group: 401-ТК");
Console.WriteLine("Variant: 5");
Console.WriteLine("Domain: Delivery Service");
Console.WriteLine(".NET: 10");

// Dependency Injection

HostApplicationBuilder builder =
    Host.CreateApplicationBuilder(args);

builder.Services.AddTransient<
    ICustomerNotifier,
    ConsoleCustomerNotifier>();

builder.Services.AddTransient<
    DeliveryApplicationService>();

builder.Logging.ClearProviders();
builder.Logging.AddConsole();

using IHost host = builder.Build();

var deliveryService = host.Services
    .GetRequiredService<DeliveryApplicationService>();

// Domain objects

var customer = new Customer
{
    Id = 1,
    Name = "Test Customer",
    Phone = "+380501234567",
    Email = "customer@example.com"
};

var address = new DeliveryAddress(
    "Poltava",
    "Central Street",
    "10");

var courier = new Courier(
    1,
    "Test Courier",
    "+380671234567");

// Successful delivery

Console.WriteLine("\n=== Successful Delivery ===");

var order = new DeliveryOrder(
    1, customer, address);

order.AddParcel(
    new Parcel(1, "Documents", 2m));

order.AssignCourier(courier);
order.StartDelivery();

deliveryService.CompleteDelivery(order);

Console.WriteLine($"Final status: {order.Status}");

// Cancelled delivery

Console.WriteLine("\n=== Cancelled Delivery ===");

var cancelledOrder = new DeliveryOrder(
    2, customer, address);

cancelledOrder.Cancel();

try
{
    deliveryService.CompleteDelivery(cancelledOrder);
}
catch (DomainRuleViolationException ex)
{
    Console.WriteLine($"Expected error: {ex.Message}");
}

Console.WriteLine(
    $"Final status: {cancelledOrder.Status}");

// Replace notification implementation

Console.WriteLine("\n=== InMemory Notification ===");

HostApplicationBuilder memoryBuilder =
    Host.CreateApplicationBuilder(args);

memoryBuilder.Services
    .AddSingleton<InMemoryCustomerNotifier>();

memoryBuilder.Services.AddSingleton<ICustomerNotifier>(
    provider => provider
        .GetRequiredService<InMemoryCustomerNotifier>());

memoryBuilder.Services
    .AddTransient<DeliveryApplicationService>();

memoryBuilder.Logging.ClearProviders();
memoryBuilder.Logging.AddConsole();

using IHost memoryHost = memoryBuilder.Build();

var memoryService = memoryHost.Services
    .GetRequiredService<DeliveryApplicationService>();

var memoryNotifier = memoryHost.Services
    .GetRequiredService<InMemoryCustomerNotifier>();

var memoryOrder = new DeliveryOrder(
    3, customer, address);

memoryOrder.AddParcel(
    new Parcel(2, "Books", 3m));

memoryOrder.AssignCourier(courier);
memoryOrder.StartDelivery();

memoryService.CompleteDelivery(memoryOrder);

Console.WriteLine(
    $"Saved notifications: {memoryNotifier.Messages.Count}");

foreach (string message in memoryNotifier.Messages)
{
    Console.WriteLine(message);
}

Console.WriteLine("\n=== SOLID Principles ===");
Console.WriteLine("SRP: Domain rules and notifications are separated.");
Console.WriteLine("DIP: Application service depends on abstractions.");
Console.WriteLine("OCP: Notification implementation can be replaced.");

Console.WriteLine("\nLaboratory Work 10 completed.");