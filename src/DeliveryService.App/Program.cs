using System.Diagnostics;
using System.Text.Json;
using DeliveryService.Domain.External;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("Modern Programming Course");
Console.WriteLine("Laboratory Work 08 - Async and HTTP");
Console.WriteLine("Student: Разумних Вадім Владиславович");
Console.WriteLine("Group: 401-ТК");
Console.WriteLine("Variant: 5");
Console.WriteLine("Domain: Delivery Service");
Console.WriteLine(".NET: 10");

try
{
    string configPath = Path.Combine(
        AppContext.BaseDirectory,
        "appsettings.json");

    string configJson =
        await File.ReadAllTextAsync(configPath);

    using JsonDocument config =
        JsonDocument.Parse(configJson);

    string baseUrl = config.RootElement
        .GetProperty("ExternalApi")
        .GetProperty("BaseUrl")
        .GetString()
        ?? throw new InvalidOperationException(
            "External API URL is missing.");

    Console.WriteLine("\n=== Configuration ===");
    Console.WriteLine($"API URL: {baseUrl}");

    using var httpClient = new HttpClient
    {
        BaseAddress = new Uri(baseUrl)
    };

    var userClient = new ExternalUserClient(httpClient);

    int[] userIds = [1, 2, 3];

    Console.WriteLine("\n=== External Customer Contacts ===");
    Console.WriteLine("Loading external contacts...");

    using var cts = new CancellationTokenSource(
        TimeSpan.FromSeconds(10));

    Stopwatch stopwatch = Stopwatch.StartNew();

    var tasks = userIds
        .Select(id => userClient.GetUserAsync(
            id, cts.Token))
        .ToArray();

    ExternalUser?[] users =
        await Task.WhenAll(tasks);

    stopwatch.Stop();

    var contacts = users
        .OfType<ExternalUser>()
        .ToList();

    Console.WriteLine($"Received: {contacts.Count}");

    foreach (var contact in contacts)
    {
        Console.WriteLine(
            $"{contact.Id} | " +
            $"{contact.Name} | " +
            $"{contact.Email}");
    }

    Console.WriteLine(
        $"Execution time: {stopwatch.ElapsedMilliseconds} ms");

    Console.WriteLine("\n=== Performance Comparison ===");

    using var sequentialCts =
        new CancellationTokenSource(
            TimeSpan.FromSeconds(10));

    Stopwatch sequentialTimer =
        Stopwatch.StartNew();

    foreach (int id in userIds)
    {
        await userClient.GetUserAsync(
            id, sequentialCts.Token);
    }

    sequentialTimer.Stop();

    using var concurrentCts =
        new CancellationTokenSource(
            TimeSpan.FromSeconds(10));

    Stopwatch concurrentTimer =
        Stopwatch.StartNew();

    await Task.WhenAll(
        userIds.Select(id =>
            userClient.GetUserAsync(
                id, concurrentCts.Token)));

    concurrentTimer.Stop();

    Console.WriteLine(
        $"Sequential requests: " +
        $"{sequentialTimer.ElapsedMilliseconds} ms");

    Console.WriteLine(
        $"Concurrent requests: " +
        $"{concurrentTimer.ElapsedMilliseconds} ms");

    if (concurrentTimer.Elapsed < sequentialTimer.Elapsed)
    {
        Console.WriteLine(
            "Concurrent requests were faster.");
    }
    else
    {
        Console.WriteLine(
            "Sequential requests were faster or equal.");
    }

    Console.WriteLine(
        "Results depend on network and server load.");

    Console.WriteLine("\n=== Domain Safety ===");
    Console.WriteLine("Contacts are demonstration data.");
    Console.WriteLine("No delivery orders were created.");
}
catch (OperationCanceledException)
{
    Console.WriteLine(
        "Request cancelled or timeout exceeded.");
}
catch (HttpRequestException ex)
{
    Console.WriteLine(
        $"HTTP error: {ex.Message}");
}
catch (JsonException ex)
{
    Console.WriteLine(
        $"JSON error: {ex.Message}");
}
catch (IOException ex)
{
    Console.WriteLine(
        $"File error: {ex.Message}");
}
catch (InvalidOperationException ex)
{
    Console.WriteLine(
        $"Configuration error: {ex.Message}");
}

Console.WriteLine("\nLaboratory Work 08 completed.");