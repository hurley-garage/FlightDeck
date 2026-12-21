using System.IO;
using System.Text.Json;
using System.Windows.Media.Imaging;
using Dashboard.Models;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Drive.v3;
using Google.Apis.Services;
using Google.Apis.Util.Store;

namespace Dashboard.Services.Storage;

public sealed class GoogleDriveStorageProvider : IStorageProvider
{
    private static readonly string[] Scopes = { DriveService.Scope.DriveReadonly };

    private static readonly Dictionary<string, string> SupportedMimeTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        ["image/png"] = "image/png",
        ["image/jpeg"] = "image/jpeg",
        ["image/webp"] = "image/webp",
        ["image/bmp"] = "image/bmp",
        ["application/pdf"] = "application/pdf",
        ["text/plain"] = "text/plain",
        ["text/markdown"] = "text/markdown",
        ["text/csv"] = "text/csv",
        ["application/json"] = "application/json",
        ["text/x-csharp"] = "text/plain"
    };

    private static readonly Dictionary<string, string> GoogleWorkspaceExportTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        ["application/vnd.google-apps.document"] = "text/plain",
        ["application/vnd.google-apps.spreadsheet"] = "text/csv"
    };

    public string ProviderName => "GoogleDrive";

    public async Task<IReadOnlyList<AttachmentItem>> SelectFilesAsync(
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        using var driveService = await CreateDriveServiceAsync(cancellationToken);
        var files = await GetSupportedFilesAsync(driveService, cancellationToken);

        if (files.Count == 0)
        {
            throw new InvalidOperationException(
                "No supported files were found in Google Drive. Supported files include images, PDFs, text, Markdown, C#, CSV, JSON, Google Docs, and Google Sheets.");
        }

        var picker = new GoogleDriveFilePickerWindow(files);
        if (picker.ShowDialog() != true)
            return Array.Empty<AttachmentItem>();

        var attachments = new List<AttachmentItem>();
        foreach (var file in picker.SelectedFiles)
        {
            cancellationToken.ThrowIfCancellationRequested();
            attachments.Add(await DownloadAttachmentAsync(driveService, file, cancellationToken));
        }

        return attachments;
    }

    private static async Task<DriveService> CreateDriveServiceAsync(CancellationToken cancellationToken)
    {
        var clientSecretsPath = ResolveClientSecretPath();

        if (!File.Exists(clientSecretsPath))
        {
            throw new FileNotFoundException(
                "Google Drive authentication requires client_secret.json in the Dashboard application folder.",
                clientSecretsPath);
        }

        var tokenPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
            ".dashboard-google-drive-token").Replace('\\', '/');

        await using var stream = new FileStream(
            clientSecretsPath,
            FileMode.Open,
            FileAccess.Read,
            FileShare.Read);

        var secrets = GoogleClientSecrets.FromStream(stream).Secrets;
        var credential = await GoogleWebAuthorizationBroker.AuthorizeAsync(
            secrets,
            Scopes,
            "Dashboard",
            cancellationToken,
            new FileDataStore(tokenPath, fullPath: true));

        return new DriveService(new BaseClientService.Initializer
        {
            HttpClientInitializer = credential,
            ApplicationName = "Dashboard"
        });
    }

    private static string ResolveClientSecretPath()
    {
        try
        {
            var appSettingsChecks = new[]
            {
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "appsettings.json"),
                Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json"),
                Path.Combine(Directory.GetCurrentDirectory(), "Dashboard", "appsettings.json")
            };

            foreach (var cfg in appSettingsChecks)
            {
                if (File.Exists(cfg))
                {
                    var doc = JsonDocument.Parse(File.ReadAllText(cfg));
                    if (doc.RootElement.TryGetProperty("RootPath", out var elem))
                    {
                        var root = elem.GetString();
                        if (!string.IsNullOrWhiteSpace(root) && Directory.Exists(root))
                        {
                            var directCandidate = Path.Combine(root, "Dashboard", "client_secret.json").Replace('\\', '/');
                            if (File.Exists(directCandidate)) return directCandidate;

                            var rootCandidate = Path.Combine(root, "client_secret.json").Replace('\\', '/');
                            if (File.Exists(rootCandidate)) return rootCandidate;
                        }
                    }
                }
            }
        }
        catch { }

        var baseCandidate = Path.Combine(AppContext.BaseDirectory, "client_secret.json").Replace('\\', '/');
        return baseCandidate;
    }

    private static async Task<List<Google.Apis.Drive.v3.Data.File>> GetSupportedFilesAsync(
        DriveService driveService,
        CancellationToken cancellationToken)
    {
        var results = new List<Google.Apis.Drive.v3.Data.File>();
        string? pageToken = null;

        do
        {
            cancellationToken.ThrowIfCancellationRequested();

            var request = driveService.Files.List();
            request.Q = "trashed = false and mimeType != 'application/vnd.google-apps.folder'";
            request.Spaces = "drive";
            request.Fields = "nextPageToken, files(id, name, mimeType, size, modifiedTime)";
            request.PageSize = 1000;
            request.PageToken = pageToken;
            request.IncludeItemsFromAllDrives = true;
            request.SupportsAllDrives = true;

            var response = await request.ExecuteAsync(cancellationToken);
            if (response.Files != null)
            {
                results.AddRange(response.Files.Where(IsSupportedFile));
            }

            pageToken = response.NextPageToken;
        }
        while (!string.IsNullOrEmpty(pageToken));

        return results
            .OrderBy(file => file.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    private static bool IsSupportedFile(Google.Apis.Drive.v3.Data.File file)
    {
        if (string.IsNullOrWhiteSpace(file.Name) || string.IsNullOrWhiteSpace(file.MimeType))
            return false;

        if (SupportedMimeTypes.ContainsKey(file.MimeType)
            || GoogleWorkspaceExportTypes.ContainsKey(file.MimeType))
        {
            return true;
        }

        var extension = Path.GetExtension(file.Name).ToLowerInvariant();
        return extension is ".png" or ".jpg" or ".jpeg" or ".webp" or ".bmp"
            or ".pdf" or ".txt" or ".md" or ".cs" or ".csv" or ".json";
    }

    private static async Task<AttachmentItem> DownloadAttachmentAsync(
        DriveService driveService,
        Google.Apis.Drive.v3.Data.File file,
        CancellationToken cancellationToken)
    {
        if (GoogleWorkspaceExportTypes.TryGetValue(file.MimeType ?? string.Empty, out var exportMime))
        {
            await using var exportStream = new MemoryStream();
            var exportRequest = driveService.Files.Export(file.Id, exportMime);
            await exportRequest.DownloadAsync(exportStream, cancellationToken);

            var exportedBytes = exportStream.ToArray();
            var displayName = file.Name ?? "Google Drive file";
            var extension = exportMime == "text/csv" ? ".csv" : ".txt";

            if (!displayName.EndsWith(extension, StringComparison.OrdinalIgnoreCase))
                displayName += extension;

            return new AttachmentItem
            {
                DisplayName = displayName,
                RawBytes = exportedBytes,
                MimeType = exportMime,
                IsImage = false
            };
        }

        await using var stream = new MemoryStream();
        var downloadRequest = driveService.Files.Get(file.Id);
        await downloadRequest.DownloadAsync(stream, cancellationToken);

        var mimeType = ResolveMimeType(file);
        var bytes = stream.ToArray();
        BitmapSource? thumbnail = null;
        var isImage = mimeType.StartsWith("image/", StringComparison.OrdinalIgnoreCase);

        if (isImage)
            thumbnail = CreateThumbnail(bytes);

        return new AttachmentItem
        {
            DisplayName = file.Name ?? "Google Drive file",
            RawBytes = bytes,
            MimeType = mimeType,
            IsImage = isImage,
            PreviewThumbnail = thumbnail
        };
    }

    private static BitmapSource? CreateThumbnail(byte[] bytes)
    {
        try
        {
            using var stream = new MemoryStream(bytes);
            var image = new BitmapImage();
            image.BeginInit();
            image.StreamSource = stream;
            image.DecodePixelWidth = 48;
            image.CacheOption = BitmapCacheOption.OnLoad;
            image.EndInit();
            image.Freeze();
            return image;
        }
        catch
        {
            return null;
        }
    }

    private static string ResolveMimeType(Google.Apis.Drive.v3.Data.File file)
    {
        if (SupportedMimeTypes.TryGetValue(file.MimeType ?? string.Empty, out var knownMime))
            return knownMime;

        return Path.GetExtension(file.Name ?? string.Empty).ToLowerInvariant() switch
        {
            ".png" => "image/png",
            ".jpg" or ".jpeg" => "image/jpeg",
            ".webp" => "image/webp",
            ".bmp" => "image/bmp",
            ".pdf" => "application/pdf",
            ".json" => "application/json",
            ".md" => "text/markdown",
            ".csv" => "text/csv",
            ".txt" or ".cs" => "text/plain",
            _ => file.MimeType ?? "application/octet-stream"
        };
    }
}