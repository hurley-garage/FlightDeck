using System.Net;
using System.Net.Http;

namespace Dashboard.Services.AIServices;

/// <summary>
/// Shared HTTP retry policy for the AI provider services (Gemini, ChatGPT, Claude).
///
/// Retries on 408 (request timeout), 429 (rate limited), and any 5xx (server
/// error / overloaded) response, plus transient network errors and timeouts.
/// A provider's <c>Retry-After</c> header is honored when present (this is
/// how OpenAI and Anthropic both signal how long to wait on a 429/5xx), and a
/// provider can optionally supply <paramref name="resolveProviderDelay"/> to
/// pull a delay out of its response body instead (Gemini embeds a
/// "retryDelay" field in its error JSON rather than using the header).
/// When neither is available, delay falls back to a fixed backoff table.
/// </summary>
public static class AIRetryHelper
{
    public const int MaxRetries = 6;

    public static readonly TimeSpan[] RetryDelays =
    {
        TimeSpan.FromSeconds(10),
        TimeSpan.FromSeconds(20),
        TimeSpan.FromSeconds(30),
        TimeSpan.FromSeconds(60),
        TimeSpan.FromSeconds(120),
        TimeSpan.FromSeconds(240)
    };

    public static bool IsRetryableStatusCode(HttpStatusCode statusCode)
    {
        var code = (int)statusCode;
        return code == 408 || code == 429 || code >= 500;
    }

    public static string GetRetryReason(HttpStatusCode statusCode)
    {
        return (int)statusCode switch
        {
            408 => "Request timed out",
            429 => "Rate limited",
            >= 500 => "Server busy",
            _ => "Temporary error"
        };
    }

    public static TimeSpan GetFallbackDelay(int attempt) =>
        RetryDelays[Math.Min(attempt, RetryDelays.Length - 1)];

    /// <summary>
    /// Sends an HTTP request built by <paramref name="requestFactory"/> (called fresh on
    /// every attempt, since a sent <see cref="HttpRequestMessage"/> cannot be resent),
    /// retrying on 408 / 429 / 5xx responses and on transient network/timeout exceptions.
    /// </summary>
    public static async Task<HttpResponseMessage> SendWithRetryAsync(
        HttpClient httpClient,
        Func<CancellationToken, Task<HttpRequestMessage>> requestFactory,
        CancellationToken cancellationToken,
        IProgress<string>? status,
        Func<string, TimeSpan?>? resolveProviderDelay = null,
        int maxRetries = MaxRetries)
    {
        for (var attempt = 0; ; attempt++)
        {
            HttpResponseMessage response;
            try
            {
                using var request = await requestFactory(cancellationToken);
                response = await httpClient.SendAsync(
                    request,
                    HttpCompletionOption.ResponseHeadersRead,
                    cancellationToken);
            }
            catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
            {
                if (attempt >= maxRetries) throw;
                await WaitBeforeRetryAsync(GetFallbackDelay(attempt), attempt + 1, maxRetries, status, cancellationToken, "Transient timeout");
                continue;
            }
            catch (HttpRequestException)
            {
                if (attempt >= maxRetries) throw;
                await WaitBeforeRetryAsync(GetFallbackDelay(attempt), attempt + 1, maxRetries, status, cancellationToken, "Transient network error");
                continue;
            }

            if (!IsRetryableStatusCode(response.StatusCode) || attempt >= maxRetries)
                return response;

            var reason = GetRetryReason(response.StatusCode);
            TimeSpan delay;

            if (response.Headers.RetryAfter?.Delta is TimeSpan retryAfter)
            {
                delay = retryAfter;
            }
            else if (resolveProviderDelay != null)
            {
                var rawJson = await response.Content.ReadAsStringAsync(cancellationToken);
                delay = resolveProviderDelay(rawJson) ?? GetFallbackDelay(attempt);
            }
            else
            {
                delay = GetFallbackDelay(attempt);
            }

            response.Dispose();

            await WaitBeforeRetryAsync(delay, attempt + 1, maxRetries, status, cancellationToken, reason);
        }
    }

    public static async Task WaitBeforeRetryAsync(
        TimeSpan delay,
        int retryNumber,
        int maxRetries,
        IProgress<string>? status,
        CancellationToken cancellationToken,
        string reason)
    {
        var remaining = Math.Max(0, (int)Math.Ceiling(delay.TotalSeconds));
        while (remaining > 0)
        {
            status?.Report($"{reason} — retrying in {remaining}s ({retryNumber}/{maxRetries})");
            await Task.Delay(TimeSpan.FromSeconds(1), cancellationToken);
            remaining--;
        }
        status?.Report($"Retrying now ({retryNumber}/{maxRetries})...");
    }
}
