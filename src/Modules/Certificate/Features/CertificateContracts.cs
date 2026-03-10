namespace FAME.Modules.Certificate.Features;

// ── Template DTOs ──────────────────────────────────────────

public sealed record CertificateTemplateDto(
    Guid Id,
    string Name,
    string? Description,
    string TemplateHtml,
    string? BackgroundImageUrl,
    bool IsActive,
    Guid? ExamTrackId,
    DateTimeOffset CreatedAt);

public sealed record CreateTemplateRequest(
    string Name,
    string TemplateHtml,
    string? Description,
    string? BackgroundImageUrl,
    Guid? ExamTrackId);

public sealed record UpdateTemplateRequest(
    string Name,
    string TemplateHtml,
    string? Description,
    string? BackgroundImageUrl,
    Guid? ExamTrackId);

// ── Issued Certificate DTOs ────────────────────────────────

public sealed record IssuedCertificateDto(
    Guid Id,
    Guid StudentId,
    string StudentName,
    string CourseName,
    string? ExamTrackName,
    decimal? ScorePercentage,
    string VerificationCode,
    string Status,
    bool IsValid,
    DateTimeOffset IssuedAt,
    DateTimeOffset? ExpiresAt,
    string? PdfUrl,
    string? TemplateName);

public sealed record IssueCertificateRequest(
    Guid StudentId,
    Guid TemplateId,
    string StudentName,
    string CourseName,
    string? ExamTrackName,
    decimal? ScorePercentage,
    DateTimeOffset? ExpiresAt);

public sealed record VerifyCertificateResult(
    bool IsValid,
    string VerificationCode,
    string? StudentName,
    string? CourseName,
    string? ExamTrackName,
    decimal? ScorePercentage,
    DateTimeOffset? IssuedAt,
    DateTimeOffset? ExpiresAt,
    string? Status,
    string Message);

public sealed record RevokeCertificateRequest(string Reason);

public sealed record MessageResponse(string Message);
