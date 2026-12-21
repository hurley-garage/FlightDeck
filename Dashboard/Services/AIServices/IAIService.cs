using Dashboard.Models;

namespace Dashboard.Services.AIServices;

public interface IAIService : IDisposable
{
    string ProviderName { get; }
    Task<string> SendMessageAsync(
        string userMessage,
        IEnumerable<AttachmentItem>? attachments = null,
        CancellationToken cancellationToken = default,
        IProgress<string>? status = null);
    Task<List<string>> GetAvailableModelsAsync();
    void ClearHistory();
}