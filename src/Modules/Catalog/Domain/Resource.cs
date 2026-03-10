using FAME.SharedKernel.Domain;

namespace FAME.Modules.Catalog.Domain;

/// <summary>
/// A downloadable attachment associated with a lecture (PDF notes, slides, sample papers, etc.).
/// Files are stored in Cloudflare R2 (S3-compatible).
/// </summary>
public sealed class Resource : AuditableEntity
{
    public string FileName { get; private set; } = string.Empty;

    public string OriginalFileName { get; private set; } = string.Empty;

    /// <summary>Full storage URL (pre-signed or public CDN).</summary>
    public string Url { get; private set; } = string.Empty;

    /// <summary>MIME content type (e.g. "application/pdf").</summary>
    public string ContentType { get; private set; } = string.Empty;

    /// <summary>File size in bytes.</summary>
    public long SizeBytes { get; private set; }

    public ResourceType Type { get; private set; } = ResourceType.Document;

    public int SortOrder { get; private set; }

    /// <summary>Foreign key to Lecture.</summary>
    public Guid LectureId { get; private set; }

    public Lecture Lecture { get; private set; } = null!;

    private Resource() { } // EF Core

    public static Resource Create(
        string fileName,
        string originalFileName,
        string url,
        string contentType,
        long sizeBytes,
        Guid lectureId,
        ResourceType type = ResourceType.Document,
        int sortOrder = 0)
    {
        return new Resource
        {
            FileName = fileName,
            OriginalFileName = originalFileName,
            Url = url,
            ContentType = contentType,
            SizeBytes = sizeBytes,
            LectureId = lectureId,
            Type = type,
            SortOrder = sortOrder
        };
    }

    public void UpdateUrl(string newUrl)
    {
        Url = newUrl;
    }
}

public enum ResourceType
{
    Document = 0,
    Slides = 1,
    Image = 2,
    Audio = 3,
    Other = 4
}
