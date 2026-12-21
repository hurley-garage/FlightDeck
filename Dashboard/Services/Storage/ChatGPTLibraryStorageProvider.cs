using System.Diagnostics;
using Dashboard.Models;
using Microsoft.Win32;

namespace Dashboard.Services.Storage;

public sealed class ChatGPTLibraryStorageProvider : IStorageProvider
{
    public string ProviderName => "ChatGPTLibrary";

    public async Task<IReadOnlyList<AttachmentItem>> SelectFilesAsync(
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        OpenChatGPTLibrary();

        await Task.Delay(1500, cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();

        var dialog = new OpenFileDialog
        {
            Title = "Select downloaded ChatGPT Library file(s)",
            Multiselect = true,
            Filter = "Supported Files|*.png;*.jpg;*.jpeg;*.webp;*.bmp;*.pdf;*.txt;*.md;*.cs;*.csv;*.json|All Files|*.*"
        };

        if (dialog.ShowDialog() != true)
            return Array.Empty<AttachmentItem>();

        cancellationToken.ThrowIfCancellationRequested();

        IReadOnlyList<AttachmentItem> attachments = dialog.FileNames
            .Select(AttachmentItem.FromFile)
            .ToList();

        return attachments;
    }

    private static void OpenChatGPTLibrary()
    {
        Process.Start(new ProcessStartInfo
        {
            FileName = "https://chatgpt.com/library",
            UseShellExecute = true
        });
    }
}