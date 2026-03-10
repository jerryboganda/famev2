namespace FAME.Infrastructure.Storage;

/// <summary>
/// Abstraction for file storage. S3-compatible (Cloudflare R2) in production.
/// </summary>
public interface IStorageService
{
    Task<string> UploadAsync(string key, Stream stream, string contentType, CancellationToken ct = default);
    Task<Stream> DownloadAsync(string key, CancellationToken ct = default);
    Task DeleteAsync(string key, CancellationToken ct = default);
    string GetPublicUrl(string key);
}

/// <summary>
/// Development file storage that stores files on the local filesystem.
/// </summary>
public sealed class LocalStorageService : IStorageService
{
    private readonly string _basePath;
    private readonly string _baseUrl;

    public LocalStorageService(string basePath = "storage", string baseUrl = "/files")
    {
        _basePath = basePath;
        _baseUrl = baseUrl;
        Directory.CreateDirectory(_basePath);
    }

    public async Task<string> UploadAsync(string key, Stream stream, string contentType, CancellationToken ct = default)
    {
        var filePath = Path.Combine(_basePath, key);
        var directory = Path.GetDirectoryName(filePath);
        if (directory is not null)
        {
            Directory.CreateDirectory(directory);
        }

        await using var fileStream = File.Create(filePath);
        await stream.CopyToAsync(fileStream, ct);

        return GetPublicUrl(key);
    }

    public Task<Stream> DownloadAsync(string key, CancellationToken ct = default)
    {
        var filePath = Path.Combine(_basePath, key);
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"File not found: {key}");
        }

        Stream stream = File.OpenRead(filePath);
        return Task.FromResult(stream);
    }

    public Task DeleteAsync(string key, CancellationToken ct = default)
    {
        var filePath = Path.Combine(_basePath, key);
        if (File.Exists(filePath))
        {
            File.Delete(filePath);
        }

        return Task.CompletedTask;
    }

    public string GetPublicUrl(string key) => $"{_baseUrl}/{key}";
}
