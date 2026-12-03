using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using DeliveryService.Domain;
using DeliveryService.Domain.Reports;

Console.OutputEncoding = Encoding.UTF8;

Console.WriteLine("Modern Programming Course");
Console.WriteLine("Laboratory Work 07 - JSON, Files and Configuration");
Console.WriteLine("Student: Разумних Вадім Владиславович");
Console.WriteLine("Group: 401-ТК");
Console.WriteLine("Variant: 5");
Console.WriteLine("Domain: Delivery Service");
Console.WriteLine(".NET: 10");

IConfiguration configuration = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false)
    .Build();

string reportPath =
    configuration["ReportSettings:FilePath"]
    ?? "data/report.json";

bool writeIndented = configuration.GetValue<bool>(
    "ReportSettings:WriteIndented", true);

string filePath = Path.Combine(
    AppContext.BaseDirectory, reportPath);

Console.WriteLine("\n=== Configuration ===");
Console.WriteLine($"Report path: {reportPath}");
Console.WriteLine($"WriteIndented: {writeIndented}");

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

var address = new DeliveryAddress(
    "Poltava", "Sobornosti Street", "10", "25");

var courier = new Courier(
    1, "Andrii Kovalenko", "0671234567");

List<DeliveryOrder> orders = [];

for (int i = 1; i <= 5; i++)
{
    var order = new DeliveryOrder(
        i,
        i % 2 == 0 ? secondCustomer : customer,
        address);

    order.AddParcel(
        new Parcel(i * 10 + 1, "Books", i * 2m));

    order.AddParcel(
        new Parcel(i * 10 + 2, "Accessories", 1m));

    if (i % 2 == 0)
    {
        order.SetDeliveryMethod(
            new ExpressDelivery());
    }

    if (i <= 3)
    {
        order.AssignCourier(courier);
        order.StartDelivery();
        order.CompleteDelivery();
    }
    else if (i == 4)
    {
        order.AssignCourier(courier);
        order.StartDelivery();
    }
    else
    {
        order.Cancel();
    }

    orders.Add(order);
}

Console.WriteLine("\n=== Report Generation ===");

var reports = DeliveryReportFactory
    .CreateReports(orders);

Console.WriteLine(
    $"Generated reports: {reports.Count}");

try
{
    Console.WriteLine("\n=== JSON Export ===");

    await JsonReportStorage.SaveAsync(
        filePath, reports, writeIndented);

    Console.WriteLine("Report saved successfully.");
    Console.WriteLine($"File: {filePath}");

    Console.WriteLine("\n=== JSON Import ===");

    var restoredReports =
        await JsonReportStorage.LoadAsync(filePath);

    foreach (var report in restoredReports)
    {
        Console.WriteLine(
            $"Delivery #{report.DeliveryId} | " +
            $"Customer: {report.CustomerName} | " +
            $"Status: {report.Status} | " +
            $"Parcels: {report.ParcelsCount} | " +
            $"Weight: {report.TotalWeight} kg | " +
            $"Cost: {report.Cost:F2} UAH");
    }

    Console.WriteLine("\n=== Statistics ===");

    int completedCount = restoredReports.Count(
        report => report.Status ==
            nameof(DeliveryStatus.Delivered));

    Console.WriteLine(
        $"Total deliveries: {restoredReports.Count}");

    Console.WriteLine(
        $"Completed deliveries: {completedCount}");
}
catch (FileNotFoundException ex)
{
    Console.WriteLine($"File not found: {ex.Message}");
}
catch (UnauthorizedAccessException ex)
{
    Console.WriteLine($"Access denied: {ex.Message}");
}
catch (IOException ex)
{
    Console.WriteLine($"File error: {ex.Message}");
}
catch (JsonException ex)
{
    Console.WriteLine($"JSON error: {ex.Message}");
}

Console.WriteLine("\n=== Error Handling Tests ===");

string missingPath = Path.Combine(
    AppContext.BaseDirectory,
    $"{Guid.NewGuid()}.json");

try
{
    await JsonReportStorage.LoadAsync(missingPath);
}
catch (FileNotFoundException)
{
    Console.WriteLine(
        "[PASS] Missing file handled correctly.");
}

string invalidPath = Path.Combine(
    AppContext.BaseDirectory,
    "data",
    "invalid.json");

try
{
    Directory.CreateDirectory(
        Path.GetDirectoryName(invalidPath)!);

    await File.WriteAllTextAsync(
        invalidPath, "{ invalid json }");

    await JsonReportStorage.LoadAsync(invalidPath);
}
catch (JsonException)
{
    Console.WriteLine(
        "[PASS] Invalid JSON handled correctly.");
}
catch (UnauthorizedAccessException ex)
{
    Console.WriteLine($"Access denied: {ex.Message}");
}
catch (IOException ex)
{
    Console.WriteLine($"File error: {ex.Message}");
}

Console.WriteLine(
    "\nLaboratory Work 07 completed.");