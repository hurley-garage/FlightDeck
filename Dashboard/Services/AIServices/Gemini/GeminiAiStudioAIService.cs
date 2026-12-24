using System.Net.Http;
using System.Text.Json;
using Dashboard.Models.Settings;
using Dashboard.Services.Configuration;

namespace Dashboard.Services.AIServices.Gemini;

public sealed class GeminiAiStudioAIService : BaseGeminiAIService
{
    private readonly string _apiKey;

    public GeminiAiStudioAIService(AgentSettings settings)
        : base(settings.AiStudio.SelectedModel?.Trim() ?? "gemini-2.5-flash")
    {
        _apiKey = DpapiHelper.DecryptOrLegacy(settings.AiStudio.ApiKey ?? string.Empty).Trim();
    }

    public override string ProviderName => "Gemini AI Studio";

    protected override Task PrepareRequestHeadersAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(_apiKey))
            throw new InvalidOperationException("Google AI Studio API key is not configured.");

        request.Headers.Authorization = null;
        return Task.CompletedTask;
    }

    protected override string BuildGenerateContentUrl()
    {
        return $"https://generativelanguage.googleapis.com/v1beta/models/{Model}:generateContent?key={Uri.EscapeDataString(_apiKey)}";
    }

    protected override string BuildStreamGenerateContentUrl()
    {
        return $"https://generativelanguage.googleapis.com/v1beta/models/{Model}:streamGenerateContent?alt=sse&key={Uri.EscapeDataString(_apiKey)}";
    }

    public override async Task<List<string>> GetAvailableModelsAsync()
    {
        if (string.IsNullOrWhiteSpace(_apiKey)) return new List<string>();

        try
        {
            using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(5) };
            var url = $"https://generativelanguage.googleapis.com/v1beta/models?key={Uri.EscapeDataString(_apiKey)}";
            var response = await client.GetAsync(url);
            if (!response.IsSuccessStatusCode) return new List<string>();

            var rawJson = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(rawJson);

            var models = new List<string>();
            if (doc.RootElement.TryGetProperty("models", out var modelList))
            {
                foreach (var item in modelList.EnumerateArray())
                {
                    if (item.TryGetProperty("name", out var nameProp))
                    {
                        var name = nameProp.GetString() ?? string.Empty;
                        if (name.StartsWith("models/"))
                            models.Add(name.Replace("models/", ""));
                    }
                }
            }
            return models.Distinct().OrderBy(m => m).ToList();
        }
        catch
        {
            return new List<string>();
        }
    }
}