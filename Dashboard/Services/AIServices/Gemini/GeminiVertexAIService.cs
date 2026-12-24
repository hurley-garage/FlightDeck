using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using Dashboard.Models.Settings;
using Dashboard.Services.Configuration;
using Google.Apis.Auth.OAuth2;

namespace Dashboard.Services.AIServices.Gemini;

public sealed class GeminiVertexAIService : BaseGeminiAIService
{
    private readonly string _projectId;
    private readonly string _location;
    private readonly GoogleCredential? _credential;

    public override string ProviderName => "Vertex AI";

    public GeminiVertexAIService(VertexAiServiceSettings settings)
        : base(string.IsNullOrWhiteSpace(settings.SelectedModel) ? "gemini-2.5-flash" : settings.SelectedModel)
    {
        _projectId = DpapiHelper.DecryptOrLegacy(settings.ProjectId);
        _location = string.IsNullOrWhiteSpace(settings.Location) ? "us-central1" : settings.Location;

        _credential = GoogleCredential.GetApplicationDefault()
            .CreateScoped("https://www.googleapis.com/auth/cloud-platform");
    }

    protected override async Task PrepareRequestHeadersAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        if (_credential == null)
            throw new InvalidOperationException("Google ADC credentials not found. Run 'gcloud auth application-default login'.");

        var token = await _credential.UnderlyingCredential.GetAccessTokenForRequestAsync(null, cancellationToken);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
    }

    protected override string BuildGenerateContentUrl()
    {
        return $"https://{_location}-aiplatform.googleapis.com/v1/projects/{_projectId}/locations/{_location}/publishers/google/models/{Model}:generateContent";
    }

    protected override string BuildStreamGenerateContentUrl()
    {
        return $"https://{_location}-aiplatform.googleapis.com/v1/projects/{_projectId}/locations/{_location}/publishers/google/models/{Model}:streamGenerateContent?alt=sse";
    }

    public override async Task<List<string>> GetAvailableModelsAsync()
    {
        try
        {
            if (_credential == null) return new List<string>();

            var token = await _credential.UnderlyingCredential.GetAccessTokenForRequestAsync();
            using var request = new HttpRequestMessage(
                HttpMethod.Get,
                $"https://{_location}-aiplatform.googleapis.com/v1/projects/{_projectId}/locations/{_location}/publishers/google/models"
            );
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(5) };
            using var response = await client.SendAsync(request);
            if (!response.IsSuccessStatusCode) return new List<string>();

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
            return models.Distinct().OrderBy(m => m).ToList();
        }
        catch
        {
            return new List<string> { "gemini-2.5-flash", "gemini-2.5-pro", "gemini-2.0-flash" };
        }
    }
}