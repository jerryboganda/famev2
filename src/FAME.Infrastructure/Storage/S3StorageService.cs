using Amazon.S3;
using Amazon.S3.Model;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace FAME.Infrastructure.Storage;

/// <summary>
/// Configuration for S3-compatible object storage (Cloudflare R2, AWS S3, MinIO).
/// </summary>
public sealed class S3StorageOptions
{
    public const string SectionName = "Storage:S3";

    /// <summary>S3-compatible endpoint URL (e.g., https://acct.r2.cloudflarestorage.com).</summary>
    public string ServiceUrl { get; set; } = string.Empty;

    /// <summary>Access key ID.</summary>
    public string AccessKey { get; set; } = string.Empty;

    /// <summary>Secret access key.</summary>
    public string SecretKey { get; set; } = string.Empty;

    /// <summary>Bucket name.</summary>
    public string BucketName { get; set; } = string.Empty;

    /// <summary>Public CDN base URL for generating public URLs (no trailing slash).</summary>
    public string PublicBaseUrl { get; set; } = string.Empty;

    /// <summary>AWS region (default us-east-1 for R2 compatibility).</summary>
    public string Region { get; set; } = "us-east-1";

    /// <summary>Whether to force path-style addressing (required for R2/MinIO).</summary>
    public bool ForcePathStyle { get; set; } = true;
}

/// <summary>
/// Production S3-compatible storage service (Cloudflare R2, AWS S3, MinIO).
/// </summary>
public sealed partial class S3StorageService : IStorageService, IDisposable
{
    private readonly AmazonS3Client _s3;
    private readonly S3StorageOptions _options;
    private readonly ILogger<S3StorageService> _logger;
    private bool _disposed;

    public S3StorageService(IOptions<S3StorageOptions> options, ILogger<S3StorageService> logger)
    {
        _options = options.Value;
        _logger = logger;

        var config = new AmazonS3Config
        {
            ServiceURL = _options.ServiceUrl,
            ForcePathStyle = _options.ForcePathStyle,
        };

        if (!string.IsNullOrEmpty(_options.Region))
        {
            config.AuthenticationRegion = _options.Region;
        }

        _s3 = new AmazonS3Client(_options.AccessKey, _options.SecretKey, config);
    }

    public async Task<string> UploadAsync(string key, Stream stream, string contentType, CancellationToken ct = default)
    {
        var request = new PutObjectRequest
        {
            BucketName = _options.BucketName,
            Key = key,
            InputStream = stream,
            ContentType = contentType,
            DisablePayloadSigning = true, // Required for Cloudflare R2
        };

        await _s3.PutObjectAsync(request, ct);
        LogUpload(key, contentType);

        return GetPublicUrl(key);
    }

    public async Task<Stream> DownloadAsync(string key, CancellationToken ct = default)
    {
        var request = new GetObjectRequest
        {
            BucketName = _options.BucketName,
            Key = key,
        };

        var response = await _s3.GetObjectAsync(request, ct);
        LogDownload(key);

        return response.ResponseStream;
    }

    public async Task DeleteAsync(string key, CancellationToken ct = default)
    {
        var request = new DeleteObjectRequest
        {
            BucketName = _options.BucketName,
            Key = key,
        };

        await _s3.DeleteObjectAsync(request, ct);
        LogDelete(key);
    }

    public string GetPublicUrl(string key)
    {
        return string.IsNullOrEmpty(_options.PublicBaseUrl)
            ? $"{_options.ServiceUrl}/{_options.BucketName}/{key}"
            : $"{_options.PublicBaseUrl}/{key}";
    }

    public void Dispose()
    {
        if (!_disposed)
        {
            _s3.Dispose();
            _disposed = true;
        }
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "[S3] Uploaded '{Key}' ({ContentType})")]
    private partial void LogUpload(string key, string contentType);

    [LoggerMessage(Level = LogLevel.Debug, Message = "[S3] Downloaded '{Key}'")]
    private partial void LogDownload(string key);

    [LoggerMessage(Level = LogLevel.Information, Message = "[S3] Deleted '{Key}'")]
    private partial void LogDelete(string key);
}
