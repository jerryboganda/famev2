using FAME.SharedKernel.Domain;

namespace FAME.Modules.Enrollment.Domain;

/// <summary>
/// Tracks completion of a single lecture by a student.
/// </summary>
public sealed class LectureProgress : Entity
{
    /// <summary>FK to CourseProgress.</summary>
    public Guid CourseProgressId { get; private set; }

    public CourseProgress CourseProgress { get; private set; } = null!;

    /// <summary>FK to Catalog.Lecture (cross-module reference).</summary>
    public Guid LectureId { get; private set; }

    /// <summary>When the lecture was marked as completed.</summary>
    public DateTimeOffset CompletedAt { get; private set; }

    /// <summary>Time spent on this lecture in seconds.</summary>
    public int TimeSpentSeconds { get; private set; }

    private LectureProgress() { } // EF Core

    internal static LectureProgress Create(Guid courseProgressId, Guid lectureId, int timeSpentSeconds = 0)
    {
        return new LectureProgress
        {
            CourseProgressId = courseProgressId,
            LectureId = lectureId,
            CompletedAt = DateTimeOffset.UtcNow,
            TimeSpentSeconds = timeSpentSeconds
        };
    }
}
