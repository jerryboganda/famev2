using FAME.Infrastructure.Storage;
using FAME.SharedKernel.Domain;
using MediatR;

namespace FAME.Modules.Catalog.Features.Media;

// ─── Upload Media (thumbnail, resource, etc.) ───────────────

public sealed record UploadMediaCommand(
    Stream FileStream,
    string FileName,
    string ContentType,
    long SizeBytes,
    string Folder) : IRequest<Result<MediaUploadResponse>>;

public sealed record MediaUploadResponse(
    string FileName,
    string Url,
    string ContentType,
    long SizeBytes);

public sealed class UploadMediaHandler(IStorageService storage)
    : IRequestHandler<UploadMediaCommand, Result<MediaUploadResponse>>
{
    private static readonly HashSet<string> AllowedImageTypes =
    [
        "image/jpeg",
        "image/png",
        "image/webp",
        "image/gif",
        "image/svg+xml"
    ];

    private static readonly HashSet<string> AllowedDocumentTypes =
    [
        "application/pdf",
        "application/msword",
        "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
        "application/vnd.ms-powerpoint",
        "application/vnd.openxmlformats-officedocument.presentationml.presentation",
        "application/vnd.ms-excel",
        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
        "text/plain"
    ];

    private static readonly HashSet<string> AllowedVideoTypes =
    [
        "video/mp4",
        "video/webm",
        "video/quicktime"
    ];

    private const long MaxImageSize = 10 * 1024 * 1024;      // 10 MB
    private const long MaxDocumentSize = 50 * 1024 * 1024;    // 50 MB
    private const long MaxVideoSize = 2048L * 1024 * 1024;    // 2 GB

    public async Task<Result<MediaUploadResponse>> Handle(
        UploadMediaCommand request, CancellationToken cancellationToken)
    {
        // Validate content type
        var isImage = AllowedImageTypes.Contains(request.ContentType);
        var isDocument = AllowedDocumentTypes.Contains(request.ContentType);
        var isVideo = AllowedVideoTypes.Contains(request.ContentType);

        if (!isImage && !isDocument && !isVideo)
        {
            return Error.Validation($"File type '{request.ContentType}' is not allowed.");
        }

        // Validate size
        var maxSize = isImage ? MaxImageSize : isVideo ? MaxVideoSize : MaxDocumentSize;
        if (request.SizeBytes > maxSize)
        {
            var maxMb = maxSize / (1024 * 1024);
            return Error.Validation($"File size exceeds the maximum of {maxMb} MB.");
        }

        // Generate unique storage key
        var extension = Path.GetExtension(request.FileName);
        var uniqueName = $"{Guid.CreateVersion7()}{extension}";
        var key = $"catalog/{request.Folder}/{uniqueName}";

        var url = await storage.UploadAsync(key, request.FileStream, request.ContentType, cancellationToken);

        return new MediaUploadResponse(
            uniqueName,
            url,
            request.ContentType,
            request.SizeBytes);
    }
}
