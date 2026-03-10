using FAME.SharedKernel.Domain;

namespace FAME.Modules.Certificate.Domain;

public enum CertificateStatus
{
    Issued,
    Revoked,
    Expired
}

/// <summary>
/// Template defining the layout, branding, and text for a certificate type.
/// </summary>
public sealed class CertificateTemplate : AuditableEntity
{
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }

    /// <summary>HTML/CSS template body with placeholders like {{StudentName}}, {{CourseName}}, {{Date}}</summary>
    public string TemplateHtml { get; private set; } = string.Empty;

    /// <summary>Optional background image URL for the certificate.</summary>
    public string? BackgroundImageUrl { get; private set; }

    public bool IsActive { get; private set; }

    /// <summary>Exam track this template is associated with (null = generic).</summary>
    public Guid? ExamTrackId { get; private set; }

    private CertificateTemplate() { }

    public static CertificateTemplate Create(
        string name, string templateHtml, string? description = null,
        string? backgroundImageUrl = null, Guid? examTrackId = null)
    {
        return new CertificateTemplate
        {
            Name = name,
            Description = description,
            TemplateHtml = templateHtml,
            BackgroundImageUrl = backgroundImageUrl,
            ExamTrackId = examTrackId,
            IsActive = true
        };
    }

    public void Update(string name, string templateHtml, string? description,
        string? backgroundImageUrl, Guid? examTrackId)
    {
        Name = name;
        TemplateHtml = templateHtml;
        Description = description;
        BackgroundImageUrl = backgroundImageUrl;
        ExamTrackId = examTrackId;
    }

    public void Activate() => IsActive = true;
    public void Deactivate() => IsActive = false;
}

/// <summary>
/// Issued certificate for a student — immutable record of achievement.
/// </summary>
public sealed class IssuedCertificate : AuditableEntity
{
    public Guid StudentId { get; private set; }
    public Guid TemplateId { get; private set; }
    public CertificateTemplate? Template { get; private set; }

    /// <summary>Unique verification code (e.g. FAME-CERT-XXXXXXXX)</summary>
    public string VerificationCode { get; private set; } = string.Empty;

    public string StudentName { get; private set; } = string.Empty;
    public string CourseName { get; private set; } = string.Empty;
    public string? ExamTrackName { get; private set; }

    /// <summary>Score or grade achieved.</summary>
    public decimal? ScorePercentage { get; private set; }

    public CertificateStatus Status { get; private set; }
    public DateTimeOffset IssuedAt { get; private set; }
    public DateTimeOffset? ExpiresAt { get; private set; }
    public DateTimeOffset? RevokedAt { get; private set; }
    public string? RevokeReason { get; private set; }

    /// <summary>Generated PDF URL stored in object storage.</summary>
    public string? PdfUrl { get; private set; }

    private IssuedCertificate() { }

    public static IssuedCertificate Issue(
        Guid studentId, Guid templateId,
        string studentName, string courseName,
        string? examTrackName, decimal? scorePercentage,
        DateTimeOffset? expiresAt = null)
    {
        return new IssuedCertificate
        {
            StudentId = studentId,
            TemplateId = templateId,
            VerificationCode = GenerateVerificationCode(),
            StudentName = studentName,
            CourseName = courseName,
            ExamTrackName = examTrackName,
            ScorePercentage = scorePercentage,
            Status = CertificateStatus.Issued,
            IssuedAt = DateTimeOffset.UtcNow,
            ExpiresAt = expiresAt
        };
    }

    public void SetPdfUrl(string url) => PdfUrl = url;

    public void Revoke(string reason)
    {
        Status = CertificateStatus.Revoked;
        RevokedAt = DateTimeOffset.UtcNow;
        RevokeReason = reason;
    }

    public bool IsValid => Status == CertificateStatus.Issued &&
                           (ExpiresAt == null || ExpiresAt > DateTimeOffset.UtcNow);

    private static string GenerateVerificationCode()
    {
        var code = Convert.ToHexString(Guid.NewGuid().ToByteArray())[..8];
        return $"FAME-CERT-{code}";
    }
}
