using FAME.Modules.Assessment.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FAME.Modules.Assessment.Infrastructure;

// ── QuestionBank ───────────────────────────────────────────────

internal sealed class QuestionBankConfiguration : IEntityTypeConfiguration<QuestionBank>
{
    public void Configure(EntityTypeBuilder<QuestionBank> builder)
    {
        builder.ToTable("question_banks");

        builder.HasKey(qb => qb.Id);

        builder.Property(qb => qb.Name).HasMaxLength(200).IsRequired();
        builder.Property(qb => qb.Slug).HasMaxLength(200).IsRequired();
        builder.Property(qb => qb.Description).HasMaxLength(2000);
        builder.Property(qb => qb.ExamTrackId);

        builder.HasIndex(qb => qb.Slug).IsUnique();

        builder.HasMany(qb => qb.Questions)
            .WithOne(q => q.QuestionBank)
            .HasForeignKey(q => q.QuestionBankId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

// ── Question ───────────────────────────────────────────────────

internal sealed class QuestionConfiguration : IEntityTypeConfiguration<Question>
{
    public void Configure(EntityTypeBuilder<Question> builder)
    {
        builder.ToTable("questions");

        builder.HasKey(q => q.Id);

        builder.Property(q => q.Stem).HasMaxLength(5000).IsRequired();
        builder.Property(q => q.Explanation).HasMaxLength(5000);
        builder.Property(q => q.ImageUrl).HasMaxLength(500);
        builder.Property(q => q.Subject).HasMaxLength(200);
        builder.Property(q => q.Topic).HasMaxLength(200);
        builder.Property(q => q.Difficulty)
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.HasIndex(q => q.QuestionBankId);
        builder.HasIndex(q => new { q.Subject, q.Topic });
        builder.HasIndex(q => q.Difficulty);

        builder.HasMany(q => q.Options)
            .WithOne(o => o.Question)
            .HasForeignKey(o => o.QuestionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(q => q.QuestionTags)
            .WithOne(qt => qt.Question)
            .HasForeignKey(qt => qt.QuestionId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

// ── QuestionOption ─────────────────────────────────────────────

internal sealed class QuestionOptionConfiguration : IEntityTypeConfiguration<QuestionOption>
{
    public void Configure(EntityTypeBuilder<QuestionOption> builder)
    {
        builder.ToTable("question_options");

        builder.HasKey(o => o.Id);

        builder.Property(o => o.Label).HasMaxLength(5).IsRequired();
        builder.Property(o => o.Text).HasMaxLength(2000).IsRequired();
        builder.Property(o => o.Explanation).HasMaxLength(2000);

        builder.HasIndex(o => new { o.QuestionId, o.SortOrder });
    }
}

// ── QuestionTag ────────────────────────────────────────────────

internal sealed class QuestionTagConfiguration : IEntityTypeConfiguration<QuestionTag>
{
    public void Configure(EntityTypeBuilder<QuestionTag> builder)
    {
        builder.ToTable("question_tags");

        builder.HasKey(qt => new { qt.QuestionId, qt.Tag });

        builder.Property(qt => qt.Tag).HasMaxLength(100).IsRequired();

        builder.HasIndex(qt => qt.Tag);
    }
}

// ── Exam ───────────────────────────────────────────────────────

internal sealed class ExamConfiguration : IEntityTypeConfiguration<Exam>
{
    public void Configure(EntityTypeBuilder<Exam> builder)
    {
        builder.ToTable("exams");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Title).HasMaxLength(300).IsRequired();
        builder.Property(e => e.Slug).HasMaxLength(300).IsRequired();
        builder.Property(e => e.Description).HasMaxLength(3000);
        builder.Property(e => e.Status)
            .HasConversion<string>()
            .HasMaxLength(20);
        builder.Property(e => e.Type)
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.HasIndex(e => e.Slug).IsUnique();
        builder.HasIndex(e => e.ExamTrackId);
        builder.HasIndex(e => e.QuestionBankId);
        builder.HasIndex(e => e.CourseId);
        builder.HasIndex(e => new { e.Status, e.Type });

        builder.HasOne(e => e.QuestionBank)
            .WithMany()
            .HasForeignKey(e => e.QuestionBankId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasMany(e => e.ExamQuestions)
            .WithOne(eq => eq.Exam)
            .HasForeignKey(eq => eq.ExamId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Ignore(e => e.DomainEvents);
    }
}

// ── ExamQuestion ───────────────────────────────────────────────

internal sealed class ExamQuestionConfiguration : IEntityTypeConfiguration<ExamQuestion>
{
    public void Configure(EntityTypeBuilder<ExamQuestion> builder)
    {
        builder.ToTable("exam_questions");

        builder.HasKey(eq => eq.Id);

        builder.HasIndex(eq => new { eq.ExamId, eq.SortOrder });
        builder.HasIndex(eq => new { eq.ExamId, eq.QuestionId }).IsUnique();

        builder.HasOne(eq => eq.Question)
            .WithMany()
            .HasForeignKey(eq => eq.QuestionId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

// ── ExamAttempt ────────────────────────────────────────────────

internal sealed class ExamAttemptConfiguration : IEntityTypeConfiguration<ExamAttempt>
{
    public void Configure(EntityTypeBuilder<ExamAttempt> builder)
    {
        builder.ToTable("exam_attempts");

        builder.HasKey(a => a.Id);

        builder.Property(a => a.ScorePercentage).HasPrecision(5, 2);
        builder.Property(a => a.Status)
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.HasIndex(a => new { a.ExamId, a.StudentId });
        builder.HasIndex(a => a.StudentId);
        builder.HasIndex(a => a.Status);

        builder.HasOne(a => a.Exam)
            .WithMany()
            .HasForeignKey(a => a.ExamId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(a => a.Answers)
            .WithOne(ans => ans.ExamAttempt)
            .HasForeignKey(ans => ans.ExamAttemptId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

// ── AttemptAnswer ──────────────────────────────────────────────

internal sealed class AttemptAnswerConfiguration : IEntityTypeConfiguration<AttemptAnswer>
{
    public void Configure(EntityTypeBuilder<AttemptAnswer> builder)
    {
        builder.ToTable("attempt_answers");

        builder.HasKey(a => a.Id);

        builder.HasIndex(a => new { a.ExamAttemptId, a.QuestionId }).IsUnique();

        builder.HasOne(a => a.Question)
            .WithMany()
            .HasForeignKey(a => a.QuestionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(a => a.SelectedOption)
            .WithMany()
            .HasForeignKey(a => a.SelectedOptionId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
