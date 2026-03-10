using FAME.Modules.Catalog.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FAME.Modules.Catalog.Infrastructure;

public sealed class ExamTrackConfiguration : IEntityTypeConfiguration<ExamTrack>
{
    public void Configure(EntityTypeBuilder<ExamTrack> builder)
    {
        builder.ToTable("exam_tracks");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Name)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(e => e.Slug)
            .HasMaxLength(150)
            .IsRequired();

        builder.HasIndex(e => e.Slug)
            .IsUnique();

        builder.Property(e => e.Description)
            .HasMaxLength(1000);

        builder.Property(e => e.IconUrl)
            .HasMaxLength(500);

        builder.HasMany(e => e.Courses)
            .WithOne(c => c.ExamTrack)
            .HasForeignKey(c => c.ExamTrackId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class CourseConfiguration : IEntityTypeConfiguration<Course>
{
    public void Configure(EntityTypeBuilder<Course> builder)
    {
        builder.ToTable("courses");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Title)
            .HasMaxLength(300)
            .IsRequired();

        builder.Property(e => e.Slug)
            .HasMaxLength(300)
            .IsRequired();

        builder.HasIndex(e => e.Slug)
            .IsUnique();

        builder.Property(e => e.Subtitle)
            .HasMaxLength(500);

        builder.Property(e => e.Description)
            .HasMaxLength(5000);

        builder.Property(e => e.ThumbnailUrl)
            .HasMaxLength(500);

        builder.Property(e => e.PreviewVideoUrl)
            .HasMaxLength(500);

        builder.Property(e => e.PricePkr)
            .HasPrecision(18, 2);

        builder.Property(e => e.PriceUsd)
            .HasPrecision(18, 2);

        builder.Property(e => e.InstructorName)
            .HasMaxLength(200);

        builder.Property(e => e.Status)
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(e => e.Level)
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.HasIndex(e => e.ExamTrackId);
        builder.HasIndex(e => e.Status);
        builder.HasIndex(e => new { e.IsFeatured, e.SortOrder });

        builder.Ignore(e => e.DomainEvents);

        builder.HasMany(e => e.Sections)
            .WithOne(s => s.Course)
            .HasForeignKey(s => s.CourseId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(e => e.CourseTags)
            .WithOne(ct => ct.Course)
            .HasForeignKey(ct => ct.CourseId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public sealed class SectionConfiguration : IEntityTypeConfiguration<Section>
{
    public void Configure(EntityTypeBuilder<Section> builder)
    {
        builder.ToTable("sections");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Title)
            .HasMaxLength(300)
            .IsRequired();

        builder.Property(e => e.Description)
            .HasMaxLength(1000);

        builder.HasIndex(e => new { e.CourseId, e.SortOrder });

        builder.HasMany(e => e.Lectures)
            .WithOne(l => l.Section)
            .HasForeignKey(l => l.SectionId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public sealed class LectureConfiguration : IEntityTypeConfiguration<Lecture>
{
    public void Configure(EntityTypeBuilder<Lecture> builder)
    {
        builder.ToTable("lectures");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Title)
            .HasMaxLength(300)
            .IsRequired();

        builder.Property(e => e.Description)
            .HasMaxLength(2000);

        builder.Property(e => e.Type)
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(e => e.VideoUrl)
            .HasMaxLength(1000);

        builder.Property(e => e.VideoStreamId)
            .HasMaxLength(200);

        builder.HasIndex(e => new { e.SectionId, e.SortOrder });

        builder.HasMany(e => e.Resources)
            .WithOne(r => r.Lecture)
            .HasForeignKey(r => r.LectureId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public sealed class ResourceConfiguration : IEntityTypeConfiguration<Resource>
{
    public void Configure(EntityTypeBuilder<Resource> builder)
    {
        builder.ToTable("resources");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.FileName)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(e => e.OriginalFileName)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(e => e.Url)
            .HasMaxLength(1000)
            .IsRequired();

        builder.Property(e => e.ContentType)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(e => e.Type)
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.HasIndex(e => e.LectureId);
    }
}

public sealed class TagConfiguration : IEntityTypeConfiguration<Tag>
{
    public void Configure(EntityTypeBuilder<Tag> builder)
    {
        builder.ToTable("tags");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Name)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(e => e.Slug)
            .HasMaxLength(100)
            .IsRequired();

        builder.HasIndex(e => e.Slug)
            .IsUnique();

        builder.Property(e => e.ColorHex)
            .HasMaxLength(7);
    }
}

public sealed class CourseTagConfiguration : IEntityTypeConfiguration<CourseTag>
{
    public void Configure(EntityTypeBuilder<CourseTag> builder)
    {
        builder.ToTable("course_tags");

        builder.HasKey(ct => new { ct.CourseId, ct.TagId });

        builder.HasOne(ct => ct.Tag)
            .WithMany()
            .HasForeignKey(ct => ct.TagId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
