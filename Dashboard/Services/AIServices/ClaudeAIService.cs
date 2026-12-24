using System.IO;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using Dashboard.Models;
using Dashboard.Models.Settings;
using Dashboard.Services.Configuration;

namespace Dashboard.Services.AIServices;

/// <summary>
/// Claude implementation using the Messages API.
/// Maintains multi-turn conversation state locally because the Messages API
/// accepts the conversation as an explicit messages array.
/// </summary>
public sealed class ClaudeAIService : IAIService
{
    private const string MessagesUrl = "https://api.anthropic.com/v1/messages";
    private const string ModelsUrl = "https://api.anthropic.com/v1/models";
    private const string AnthropicVersion = "2023-06-01";

    private readonly HttpClient _httpClient;
    private readonly string _apiKey;
    private readonly string _model;
    private readonly List<ClaudeMessage> _history = new();

    public ClaudeAIService(AgentSettings settings)
    {
        _apiKey = DpapiHelper.DecryptOrLegacy(settings.Claude.ApiKey ?? string.Empty).Trim();
        _model = settings.Claude.SelectedModel?.Trim() ?? "claude-sonnet-5";
        _httpClient = new HttpClient
        {
            Timeout = TimeSpan.FromMinutes(10)
        };
    }

    public string ProviderName => "Claude";

    public void Dispose() => _httpClient.Dispose();

    public void ClearHistory() => _history.Clear();

    public async Task<List<string>> GetAvailableModelsAsync()
    {
        var fallback = new List<string>
        {
            "claude-sonnet-5",
            "claude-opus-5",
            "claude-sonnet-4-6",
            "claude-opus-4-8"
        };

        if (string.IsNullOrWhiteSpace(_apiKey))
            return fallback;

        try
        {
            using var request = CreateRequest(HttpMethod.Get, ModelsUrl);
            using var response = await _httpClient.SendAsync(request);
            var rawJson = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode)
                return fallback;

            using var doc = JsonDocument.Parse(rawJson);
            if (!doc.RootElement.TryGetProperty("data", out var data) || data.ValueKind != JsonValueKind.Array)
                return fallback;

            var models = data.EnumerateArray()
                .Where(x => x.TryGetProperty("id", out var id) && !string.IsNullOrWhiteSpace(id.GetString()))
                .Select(x => x.GetProperty("id").GetString()!)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderByDescending(IsPreferredModel)
                .ThenBy(x => x, StringComparer.OrdinalIgnoreCase)
                .ToList();

            return models.Count > 0 ? models : fallback;
        }
        catch
        {
            return fallback;
        }
    }

    public async Task<string> SendMessageAsync(
        string userMessage,
        IEnumerable<AttachmentItem>? attachments = null,
        CancellationToken cancellationToken = default,
        IProgress<string>? status = null)
    {
        if (string.IsNullOrWhiteSpace(_apiKey))
            throw new InvalidOperationException("Anthropic API key is not configured.");

        if (string.IsNullOrWhiteSpace(_model))
            throw new InvalidOperationException("Anthropic model is not configured.");

        var content = new List<object>();

        if (!string.IsNullOrWhiteSpace(userMessage))
        {
            content.Add(new
            {
                type = "text",
                text = userMessage
            });
        }

        if (attachments != null)
        {
            foreach (var attachment in attachments)
                await AddAttachmentAsync(content, attachment, cancellationToken);
        }

        if (content.Count == 0)
            throw new InvalidOperationException("There is no text or supported attachment to send.");

        var messages = new List<object>(_history.Count + 1);
        messages.AddRange(_history.Select(x => new { role = x.Role, content = x.Content }));
        messages.Add(new { role = "user", content });

        var requestBody = new Dictionary<string, object>
        {
            ["model"] = _model,
            ["max_tokens"] = 8192,
            ["messages"] = messages
        };

        var requestJson = JsonSerializer.Serialize(requestBody);

        using var response = await AIRetryHelper.SendWithRetryAsync(
            _httpClient,
            ct =>
            {
                var request = CreateRequest(HttpMethod.Post, MessagesUrl);
                request.Content = new StringContent(requestJson, Encoding.UTF8, "application/json");
                return Task.FromResult(request);
            },
            cancellationToken,
            status);

        var rawJson = await response.Content.ReadAsStringAsync(cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            var requestId = response.Headers.TryGetValues("request-id", out var requestIds)
                ? requestIds.FirstOrDefault()
                : null;
            var detail = ExtractApiError(rawJson);
            var requestSuffix = string.IsNullOrWhiteSpace(requestId)
                ? string.Empty
                : $" Request ID: {requestId}.";

            throw new HttpRequestException(
                $"Anthropic Error ({(int)response.StatusCode} {response.ReasonPhrase}): {detail}{requestSuffix}");
        }

        using var document = JsonDocument.Parse(rawJson);
        var replyText = ExtractOutputText(document.RootElement);
        if (string.IsNullOrWhiteSpace(replyText))
            throw new InvalidOperationException("Anthropic returned a successful response without any text output.");

        _history.Add(new ClaudeMessage("user", content));
        _history.Add(new ClaudeMessage("assistant", new object[]
        {
            new { type = "text", text = replyText }
        }));

        return replyText;
    }

    private HttpRequestMessage CreateRequest(HttpMethod method, string url)
    {
        var request = new HttpRequestMessage(method, url);
        request.Headers.TryAddWithoutValidation("x-api-key", _apiKey);
        request.Headers.TryAddWithoutValidation("anthropic-version", AnthropicVersion);
        return request;
    }

    private static async Task AddAttachmentAsync(
        List<object> content,
        AttachmentItem attachment,
        CancellationToken cancellationToken)
    {
        byte[]? bytes = attachment.RawBytes;

        if (bytes == null && !string.IsNullOrWhiteSpace(attachment.FilePath) && File.Exists(attachment.FilePath))
            bytes = await File.ReadAllBytesAsync(attachment.FilePath, cancellationToken);

        if (bytes == null)
            throw new InvalidOperationException($"The attachment '{attachment.DisplayName}' could not be read.");

        if (attachment.IsImage)
        {
            content.Add(new
            {
                type = "image",
                source = new
                {
                    type = "base64",
                    media_type = attachment.MimeType,
                    data = Convert.ToBase64String(bytes)
                }
            });
            return;
        }

        if (string.Equals(attachment.MimeType, "application/pdf", StringComparison.OrdinalIgnoreCase))
        {
            content.Add(new
            {
                type = "document",
                source = new
                {
                    type = "base64",
                    media_type = "application/pdf",
                    data = Convert.ToBase64String(bytes)
                }
            });
            return;
        }

        if (IsTextAttachment(attachment.MimeType))
        {
            var text = Encoding.UTF8.GetString(bytes);
            content.Add(new
            {
                type = "text",
                text = $"--- File: {attachment.DisplayName} ---\n{text}\n--- End File ---"
            });
            return;
        }

        throw new InvalidOperationException(
            $"The attachment '{attachment.DisplayName}' is not a supported image, PDF, or text document for Claude.");
    }

    private static bool IsTextAttachment(string mimeType)
    {
        return mimeType.StartsWith("text/", StringComparison.OrdinalIgnoreCase)
            || string.Equals(mimeType, "application/json", StringComparison.OrdinalIgnoreCase)
            || string.Equals(mimeType, "application/xml", StringComparison.OrdinalIgnoreCase)
            || string.Equals(mimeType, "application/javascript", StringComparison.OrdinalIgnoreCase);
    }

    private static bool IsPreferredModel(string model)
    {
        return model.Contains("sonnet-5", StringComparison.OrdinalIgnoreCase)
            || model.Contains("opus-5", StringComparison.OrdinalIgnoreCase)
            || model.Contains("sonnet-4-6", StringComparison.OrdinalIgnoreCase)
            || model.Contains("opus-4-8", StringComparison.OrdinalIgnoreCase);
    }

    private static string ExtractOutputText(JsonElement root)
    {
        var builder = new StringBuilder();

        if (root.TryGetProperty("content", out var content) && content.ValueKind == JsonValueKind.Array)
        {
            foreach (var part in content.EnumerateArray())
            {
                if (part.TryGetProperty("type", out var type)
                    && string.Equals(type.GetString(), "text", StringComparison.OrdinalIgnoreCase)
                    && part.TryGetProperty("text", out var text)
                    && text.ValueKind == JsonValueKind.String)
                {
                    if (builder.Length > 0) builder.AppendLine();
                    builder.Append(text.GetString());
                }
            }
        }

        return builder.ToString();
    }

    private static string ExtractApiError(string rawJson)
    {
        try
        {
            using var doc = JsonDocument.Parse(rawJson);
            if (doc.RootElement.TryGetProperty("error", out var error))
            {
                if (error.TryGetProperty("message", out var message))
                    return message.GetString() ?? rawJson;
            }
        }
        catch
        {
            // Fall through to the raw response.
        }

        return string.IsNullOrWhiteSpace(rawJson) ? "Unknown Anthropic API error." : rawJson;
    }

    private sealed record ClaudeMessage(string Role, object Content);
}