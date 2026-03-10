using FAME.SharedKernel.Domain;

namespace FAME.Modules.Enrollment.Domain;

/// <summary>
/// Tracks a student's progress through a course.
/// Progress is updated as the student completes lectures.
/// </summary>
public sealed class CourseProgress : AuditableEntity
{
    /// <summary>FK to Identity.User (the student).</summary>
    public Guid StudentId { get; private set; }

    /// <summary>FK to Catalog.Course (cross-module reference).</summary>
    public Guid CourseId { get; private set; }

    /// <summary>Total lectures in the course (denormalized for percentage calc).</summary>
    public int TotalLectures { get; private set; }

    /// <summary>Number of lectures completed.</summary>
    public int CompletedLectures { get; private set; }

    /// <summary>Completion percentage (0-100).</summary>
    public decimal PercentComplete { get; private set; }

    /// <summary>When the student last accessed the course.</summary>
    public DateTimeOffset LastAccessedAt { get; private set; }

    /// <summary>FK to the last lecture the student was viewing.</summary>
    public Guid? LastLectureId { get; private set; }

    /// <summary>Position in seconds (for video lectures).</summary>
    public int LastPositionSeconds { get; private set; }

    /// <summary>Total time spent on this course in seconds.</summary>
    public int TotalTimeSeconds { get; private set; }

    /// <summary>Whether the student has completed the entire course.</summary>
    public bool IsCompleted { get; private set; }

    /// <summary>When the course was completed.</summary>
    public DateTimeOffset? CompletedAt { get; private set; }

    // Navigation — individual lecture completions
    private readonly List<LectureProgress> _lectureProgress = [];
    public IReadOnlyCollection<LectureProgress> LectureProgress => _lectureProgress.AsReadOnly();

    private CourseProgress() { } // EF Core

    public static CourseProgress Create(Guid studentId, Guid courseId, int totalLectures)
    {
        return new CourseProgress
        {
            StudentId = studentId,
            CourseId = courseId,
            TotalLectures = totalLectures,
            LastAccessedAt = DateTimeOffset.UtcNow
        };
    }

    public void UpdateAccess(Guid? lectureId = null, int positionSeconds = 0, int timeSpent = 0)
    {
        LastAccessedAt = DateTimeOffset.UtcNow;
        if (lectureId.HasValue)
        {
            LastLectureId = lectureId.Value;
            LastPositionSeconds = positionSeconds;
        }
        TotalTimeSeconds += timeSpent;
    }

    public void MarkLectureCompleted(Guid lectureId)
    {
        if (_lectureProgress.Any(lp => lp.LectureId == lectureId))
            return; // Already completed

        _lectureProgress.Add(Domain.LectureProgress.Create(Id, lectureId));
        CompletedLectures = _lectureProgress.Count;
        RecalculatePercentage();
    }

    public void SetTotalLectures(int total)
    {
        TotalLectures = total;
        RecalculatePercentage();
    }

    private void RecalculatePercentage()
    {
        PercentComplete = TotalLectures > 0
            ? Math.Round((decimal)CompletedLectures / TotalLectures * 100, 2)
            : 0;

        if (CompletedLectures >= TotalLectures && TotalLectures > 0 && !IsCompleted)
        {
            IsCompleted = true;
            CompletedAt = DateTimeOffset.UtcNow;
        }
    }
}
