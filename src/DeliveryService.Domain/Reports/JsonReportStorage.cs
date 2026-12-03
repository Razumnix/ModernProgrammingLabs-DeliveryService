using System.Text.Json;

namespace DeliveryService.Domain.Reports;

public static class JsonReportStorage
{
    public static async Task SaveAsync(
        string filePath,
        List<DeliveryReport> reports,
        bool writeIndented = true)
    {
        var options = new JsonSerializerOptions
        {
            WriteIndented = writeIndented
        };

        string json = JsonSerializer.Serialize(
            reports, options);

        string? directory = Path.GetDirectoryName(
            filePath);

        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        await File.WriteAllTextAsync(filePath, json);
    }

    public static async Task<List<DeliveryReport>> LoadAsync(
        string filePath)
    {
        string json = await File.ReadAllTextAsync(
            filePath);

        return JsonSerializer
            .Deserialize<List<DeliveryReport>>(json)
            ?? throw new JsonException(
                "Report contains no data.");
    }
}