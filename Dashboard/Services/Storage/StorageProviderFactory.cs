namespace Dashboard.Services.Storage;

public static class StorageProviderFactory
{
    public static IStorageProvider Create(string? providerName)
    {
        var normalized = (providerName ?? string.Empty).Trim().ToLowerInvariant();

        return normalized switch
        {
            "googledrive" or "google drive" or "gdrive" => new GoogleDriveStorageProvider(),
            "chatgptlibrary" or "chatgpt library" or "chatgpt" => new ChatGPTLibraryStorageProvider(),
            _ => new LocalStorageProvider()
        };
    }
}