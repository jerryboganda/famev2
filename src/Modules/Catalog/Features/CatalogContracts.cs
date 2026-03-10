using FAME.Modules.Catalog.Domain;

namespace FAME.Modules.Catalog.Features;

// ─── Exam Track DTOs ────────────────────────────────────────

public sealed record ExamTrackDto(
    Guid Id,
    string Name,
    string Slug,
    string? Description,
    string? IconUrl,
    int SortOrder,
    bool IsActive,
    int CourseCount);

public sealed record CreateExamTrackRequest(
    string Name,
    string Slug,
    string? Description,
    string? IconUrl,
    int SortOrder = 0);

public sealed record UpdateExamTrackRequest(
    string Name,
    string Slug,
    string? Description,
    string? IconUrl,
    int SortOrder);

// ─── Course DTOs ────────────────────────────────────────────

public sealed record CourseListDto(
    Guid Id,
    string Title,
    string Slug,
    string? Subtitle,
    string? ThumbnailUrl,
    DifficultyLevel Level,
    int DurationMinutes,
    int LectureCount,
    decimal? PricePkr,
    decimal? PriceUsd,
    CourseStatus Status,
    bool IsFeatured,
    string? InstructorName,
    Guid ExamTrackId,
    string ExamTrackName,
    DateTimeOffset? PublishedAt);

public sealed record CourseDetailDto(
    Guid Id,
    string Title,
    string Slug,
    string? Subtitle,
    string? Description,
    string? ThumbnailUrl,
    string? PreviewVideoUrl,
    DifficultyLevel Level,
    int DurationMinutes,
    int LectureCount,
    decimal? PricePkr,
    decimal? PriceUsd,
    CourseStatus Status,
    bool IsFeatured,
    int SortOrder,
    Guid? InstructorId,
    string? InstructorName,
    Guid ExamTrackId,
    string ExamTrackName,
    DateTimeOffset? PublishedAt,
    DateTimeOffset CreatedAt,
    IReadOnlyList<SectionDto> Sections,
    IReadOnlyList<string> Tags);

public sealed record CreateCourseRequest(
    string Title,
    string Slug,
    Guid ExamTrackId,
    string? Subtitle = null,
    string? Description = null,
    string? ThumbnailUrl = null,
    DifficultyLevel Level = DifficultyLevel.Beginner,
    decimal? PricePkr = null,
    decimal? PriceUsd = null,
    Guid? InstructorId = null,
    string? InstructorName = null);

public sealed record UpdateCourseRequest(
    string Title,
    string Slug,
    string? Subtitle,
    string? Description,
    string? ThumbnailUrl,
    string? PreviewVideoUrl,
    DifficultyLevel Level,
    decimal? PricePkr,
    decimal? PriceUsd,
    Guid? InstructorId,
    string? InstructorName,
    bool IsFeatured,
    int SortOrder);

// ─── Section DTOs ───────────────────────────────────────────

public sealed record SectionDto(
    Guid Id,
    string Title,
    string? Description,
    int SortOrder,
    bool IsPublished,
    IReadOnlyList<LectureDto> Lectures);

public sealed record CreateSectionRequest(
    string Title,
    string? Description = null,
    int SortOrder = 0);

public sealed record UpdateSectionRequest(
    string Title,
    string? Description,
    int SortOrder,
    bool IsPublished);

// ─── Lecture DTOs ───────────────────────────────────────────

public sealed record LectureDto(
    Guid Id,
    string Title,
    string? Description,
    LectureType Type,
    string? VideoUrl,
    int DurationMinutes,
    bool IsFreePreview,
    bool IsPublished,
    int SortOrder,
    IReadOnlyList<ResourceDto> Resources);

public sealed record CreateLectureRequest(
    string Title,
    LectureType Type = LectureType.Video,
    string? Description = null,
    string? VideoUrl = null,
    string? VideoStreamId = null,
    string? ContentHtml = null,
    int DurationMinutes = 0,
    bool IsFreePreview = false,
    int SortOrder = 0);

public sealed record UpdateLectureRequest(
    string Title,
    string? Description,
    LectureType Type,
    string? VideoUrl,
    string? VideoStreamId,
    string? ContentHtml,
    int DurationMinutes,
    bool IsFreePreview,
    bool IsPublished,
    int SortOrder);

// ─── Resource DTOs ──────────────────────────────────────────

public sealed record ResourceDto(
    Guid Id,
    string FileName,
    string OriginalFileName,
    string Url,
    string ContentType,
    long SizeBytes,
    ResourceType Type,
    int SortOrder);

// ─── Common ─────────────────────────────────────────────────

public sealed record MessageResponse(string Message);
