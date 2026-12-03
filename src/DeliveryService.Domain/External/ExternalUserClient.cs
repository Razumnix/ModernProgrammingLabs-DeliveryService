using System.Net.Http.Json;

namespace DeliveryService.Domain.External;

public sealed class ExternalUserClient
{
    private readonly HttpClient _httpClient;

    public ExternalUserClient(HttpClient httpClient)
    {
        ArgumentNullException.ThrowIfNull(httpClient);

        _httpClient = httpClient;
    }

    public async Task<ExternalUser?> GetUserAsync(
        int id,
        CancellationToken token)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);

        return await _httpClient
            .GetFromJsonAsync<ExternalUser>(
                $"users/{id}", token);
    }
}