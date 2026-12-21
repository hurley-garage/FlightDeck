using System.IO;
using System.Windows.Media.Imaging;

namespace Dashboard.Models;

public class AttachmentItem
{
    public string DisplayName { get; set; } = string.Empty;
    public string? FilePath { get; set; }
    public byte[]? RawBytes { get; set; }
    public string MimeType { get; set; } = "application/octet-stream";
    public bool IsImage { get; set; }
    public BitmapSource? PreviewThumbnail { get; set; }

    public static AttachmentItem FromFile(string filePath)
    {
        var ext = Path.GetExtension(filePath).ToLowerInvariant();
        var isImg = ext is ".png" or ".jpg" or ".jpeg" or ".webp" or ".bmp";
        var mime = ext switch
        {
            ".png" => "image/png",
            ".jpg" or ".jpeg" => "image/jpeg",
            ".webp" => "image/webp",
            ".bmp" => "image/bmp",
            ".pdf" => "application/pdf",
            ".json" => "application/json",
            ".txt" => "text/plain",
            ".md" => "text/markdown",
            ".cs" => "text/plain",
            ".csv" => "text/csv",
            _ => "application/octet-stream"
        };

        BitmapImage? thumb = null;
        if (isImg)
        {
            thumb = new BitmapImage();
            thumb.BeginInit();
            thumb.UriSource = new Uri(filePath, UriKind.Absolute);
            thumb.DecodePixelWidth = 48;
            thumb.CacheOption = BitmapCacheOption.OnLoad;
            thumb.EndInit();
            thumb.Freeze();
        }

        return new AttachmentItem
        {
            DisplayName = Path.GetFileName(filePath),
            FilePath = filePath,
            IsImage = isImg,
            MimeType = mime,
            PreviewThumbnail = thumb
        };
    }

    public static AttachmentItem FromClipboardBitmap(BitmapSource bitmap)
    {
        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(bitmap));
        using var ms = new MemoryStream();
        encoder.Save(ms);
        var bytes = ms.ToArray();

        return new AttachmentItem
        {
            DisplayName = $"Screenshot_{DateTime.Now:HHmmss}.png",
            RawBytes = bytes,
            IsImage = true,
            MimeType = "image/png",
            PreviewThumbnail = bitmap
        };
    }
}