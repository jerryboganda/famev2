using FAME.Modules.Certificate.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FAME.Modules.Certificate.Infrastructure;

public sealed class CertificateTemplateConfiguration : IEntityTypeConfiguration<CertificateTemplate>
{
    public void Configure(EntityTypeBuilder<CertificateTemplate> builder)
    {
        builder.ToTable("certificate_templates");
        builder.HasKey(t => t.Id);

        builder.Property(t => t.Name).HasMaxLength(300).IsRequired();
        builder.Property(t => t.Description).HasMaxLength(1000);
        builder.Property(t => t.TemplateHtml).HasColumnType("text").IsRequired();
        builder.Property(t => t.BackgroundImageUrl).HasMaxLength(1000);

        builder.HasIndex(t => t.IsActive);
        builder.HasIndex(t => t.ExamTrackId);
    }
}

public sealed class IssuedCertificateConfiguration : IEntityTypeConfiguration<IssuedCertificate>
{
    public void Configure(EntityTypeBuilder<IssuedCertificate> builder)
    {
        builder.ToTable("issued_certificates");
        builder.HasKey(c => c.Id);

        builder.Property(c => c.VerificationCode).HasMaxLength(50).IsRequired();
        builder.Property(c => c.StudentName).HasMaxLength(300).IsRequired();
        builder.Property(c => c.CourseName).HasMaxLength(500).IsRequired();
        builder.Property(c => c.ExamTrackName).HasMaxLength(300);
        builder.Property(c => c.ScorePercentage).HasPrecision(5, 2);
        builder.Property(c => c.Status).HasConversion<string>().HasMaxLength(50);
        builder.Property(c => c.RevokeReason).HasMaxLength(1000);
        builder.Property(c => c.PdfUrl).HasMaxLength(1000);

        builder.HasIndex(c => c.VerificationCode).IsUnique();
        builder.HasIndex(c => c.StudentId);
        builder.HasIndex(c => c.TemplateId);
        builder.HasIndex(c => c.Status);

        builder.HasOne(c => c.Template)
            .WithMany()
            .HasForeignKey(c => c.TemplateId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Ignore(c => c.IsValid);
    }
}
