using System.Text.Json;
using StudentManagement.Core.Interfaces;

namespace StudentManagement.Infrastructure.Api;

public class ApiClient : IApiClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger _logger;

    public ApiClient(HttpClient httpClient, ILogger logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<string> FetchQuoteAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.GetAsync("https://api.quotable.io/random", cancellationToken);
            var content = await response.Content.ReadAsStringAsync(cancellationToken);
            using var doc = JsonDocument.Parse(content);
            return doc.RootElement.TryGetProperty("content", out var quote)
                ? quote.GetString() ?? "Quote unavailable"
                : "Quote unavailable";
        }
        catch (Exception ex)
        {
            _logger.Warning($"Failed to fetch quote: {ex.Message}");
            throw;
        }
    }
}
