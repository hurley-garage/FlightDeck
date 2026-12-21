
using Dashboard.Models;
using Microsoft.Win32;

namespace Dashboard.Services.Storage;

public sealed class LocalStorageProvider : IStorageProvider
{
    public string ProviderName => "Local";

    public Task<IReadOnlyList<AttachmentItem>> SelectFilesAsync(
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var dialog = new OpenFileDialog
        {
            Title = "Select File(s) or Image(s)",
            Multiselect = true,
            Filter = "Supported Files|*.png;*.jpg;*.jpeg;*.webp;*.bmp;*.pdf;*.txt;*.md;*.cs;*.csv;*.json|All Files|*.*"
        };

        if (dialog.ShowDialog() != true)
            return Task.FromResult<IReadOnlyList<AttachmentItem>>(Array.Empty<AttachmentItem>());

        cancellationToken.ThrowIfCancellationRequested();

        IReadOnlyList<AttachmentItem> attachments = dialog.FileNames
            .Select(AttachmentItem.FromFile)
            .ToList();

        return Task.FromResult(attachments);
    }
}