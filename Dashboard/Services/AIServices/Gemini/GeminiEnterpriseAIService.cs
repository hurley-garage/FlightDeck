using System.Net.Http;
using System.Text.Json;
using Dashboard.Models.Settings;
using Dashboard.Services.Configuration;

namespace Dashboard.Services.AIServices.Gemini;

public sealed class GeminiEnterpriseAIService : BaseGeminiAIService
{
    private readonly string _apiKey;
    private readonly string _endpoint;

    public GeminiEnterpriseAIService(AgentSettings settings)
        : base(settings.EnterpriseAi.SelectedModel?.Trim() ?? "gemini-2.5-pro")
    {
        _apiKey = DpapiHelper.DecryptOrLegacy(settings.EnterpriseAi.ApiKey ?? string.Empty).Trim();
        _endpoint = settings.EnterpriseAi.Endpoint?.Trim() ?? string.Empty;
    }

    public override string ProviderName => "Gemini Enterprise AI";

    protected override Task PrepareRequestHeadersAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(_apiKey))
            throw new InvalidOperationException("Google Enterprise API key is not configured.");

        request.Headers.Authorization = null;
        return Task.CompletedTask;
    }

    protected override string BuildGenerateContentUrl()
    {
        var baseEndpoint = GetNormalizedBaseEndpoint();

        return baseEndpoint.EndsWith("/v1", StringComparison.OrdinalIgnoreCase)
            ? $"{baseEndpoint}/publishers/google/models/{Model}:generateContent?key={Uri.EscapeDataString(_apiKey)}"
            : $"{baseEndpoint}/v1/publishers/google/models/{Model}:generateContent?key={Uri.EscapeDataString(_apiKey)}";
    }

    protected override string BuildStreamGenerateContentUrl()
    {
        var baseEndpoint = GetNormalizedBaseEndpoint();

        return baseEndpoint.EndsWith("/v1", StringComparison.OrdinalIgnoreCase)
            ? $"{baseEndpoint}/publishers/google/models/{Model}:streamGenerateContent?alt=sse&key={Uri.EscapeDataString(_apiKey)}"
            : $"{baseEndpoint}/v1/publishers/google/models/{Model}:streamGenerateContent?alt=sse&key={Uri.EscapeDataString(_apiKey)}";
    }

    public override async Task<List<string>> GetAvailableModelsAsync()
    {
        var fallback = new List<string> { "gemini-2.5-pro", "gemini-2.5-flash", "gemini-2.0-flash" };
        if (string.IsNullOrWhiteSpace(_apiKey)) return fallback;

        try
        {
            using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(5) };
            var baseEndpoint = GetNormalizedBaseEndpoint();
            var prefix = baseEndpoint.EndsWith("/v1", StringComparison.OrdinalIgnoreCase) ? baseEndpoint : $"{baseEndpoint}/v1";
            var url = $"{prefix}/publishers/google/models?key={Uri.EscapeDataString(_apiKey)}";

            using var response = await client.GetAsync(url);
            if (!response.IsSuccessStatusCode) return fallback;

            var rawJson = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(rawJson);

            var models = new List<string>();
            if (doc.RootElement.TryGetProperty("publisherModels", out var pubModels))
            {
                foreach (var item in pubModels.EnumerateArray())
                {
                    if (item.TryGetProperty("name", out var nameProp))
                    {
                        var fullName = nameProp.GetString() ?? string.Empty;
                        var shortName = fullName.Substring(fullName.LastIndexOf('/') + 1);
                        if (shortName.StartsWith("gemini"))
                        {
                            models.Add(shortName);
                        }
                    }
                }
            }

            return models.Count > 0 ? models.Distinct().OrderBy(m => m).ToList() : fallback;
        }
        catch
        {
            return fallback;
        }
    }

    private string GetNormalizedBaseEndpoint()
    {
        return string.IsNullOrWhiteSpace(_endpoint)
            ? "https://aiplatform.googleapis.com/v1"
            : _endpoint.TrimEnd('/');
    }
}