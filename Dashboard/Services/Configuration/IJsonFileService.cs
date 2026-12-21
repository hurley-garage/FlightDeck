namespace Dashboard.Services.Configuration;

public interface IJsonFileService
{
    Task<T> LoadAsync<T>(string filePath, Func<T>? defaultFactory = null) where T : class, new();
    Task SaveAsync<T>(string filePath, T data);
    T Load<T>(string filePath, Func<T>? defaultFactory = null) where T : class, new();
    void Save<T>(string filePath, T data);
}