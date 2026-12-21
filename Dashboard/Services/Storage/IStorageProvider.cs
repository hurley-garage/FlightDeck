using Dashboard.Models;

namespace Dashboard.Services.Storage;

public interface IStorageProvider
{
    string ProviderName { get; }

    Task<IReadOnlyList<AttachmentItem>> SelectFilesAsync(
        CancellationToken cancellationToken = default);
}