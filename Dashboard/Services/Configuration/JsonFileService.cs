using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Dashboard.Services.Configuration;

public sealed class JsonFileService : IJsonFileService
{
    private static readonly JsonSerializerOptions DefaultOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        WriteIndented = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.Never
    };

    public T Load<T>(string filePath, Func<T>? defaultFactory = null) where T : class, new()
    {
        if (!File.Exists(filePath))
        {
            var fallback = defaultFactory?.Invoke() ?? new T();
            Save(filePath, fallback);
            return fallback;
        }

        var json = File.ReadAllText(filePath);
        return JsonSerializer.Deserialize<T>(json, DefaultOptions) ?? defaultFactory?.Invoke() ?? new T();
    }

    public async Task<T> LoadAsync<T>(string filePath, Func<T>? defaultFactory = null) where T : class, new()
    {
        if (!File.Exists(filePath))
        {
            var fallback = defaultFactory?.Invoke() ?? new T();
            await SaveAsync(filePath, fallback);
            return fallback;
        }

        using var stream = File.OpenRead(filePath);
        var result = await JsonSerializer.DeserializeAsync<T>(stream, DefaultOptions);
        return result ?? defaultFactory?.Invoke() ?? new T();
    }

    public void Save<T>(string filePath, T data)
    {
        EnsureDirectoryExists(filePath);
        var json = JsonSerializer.Serialize(data, DefaultOptions);
        File.WriteAllText(filePath, json);
    }

    public async Task SaveAsync<T>(string filePath, T data)
    {
        EnsureDirectoryExists(filePath);
        using var stream = File.Create(filePath);
        await JsonSerializer.SerializeAsync(stream, data, DefaultOptions);
    }

    private static void EnsureDirectoryExists(string filePath)
    {
        var directory = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrWhiteSpace(directory) && !Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }
    }
}