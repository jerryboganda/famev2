using FAME.SharedKernel.Domain;

namespace FAME.Modules.Assessment.Domain;

/// <summary>
/// An exam (test/mock) definition. Exams are created from question banks
/// and define time limits, passing scores, and question selection criteria.
/// E.g. "PLAB 1 Mock Test - January 2026", "Anatomy Chapter Test".
/// </summary>
public sealed class Exam : SoftDeletableEntity, IHasDomainEvents
{
    public string Title { get; private set; } = string.Empty;

    public string Slug { get; private set; } = string.Empty;

    public string? Description { get; private set; }

    /// <summary>Total number of questions in this exam.</summary>
    public int TotalQuestions { get; private set; }

    /// <summary>Time limit in minutes. Null = untimed.</summary>
    public int? TimeLimitMinutes { get; private set; }

    /// <summary>Passing percentage (0-100). Null = no pass/fail.</summary>
    public int? PassingPercentage { get; private set; }

    /// <summary>Whether to shuffle question order for each attempt.</summary>
    public bool ShuffleQuestions { get; private set; } = true;

    /// <summary>Whether to shuffle option order within each question.</summary>
    public bool ShuffleOptions { get; private set; } = true;

    /// <summary>Whether to show correct answers after submission.</summary>
    public bool ShowAnswersAfterSubmission { get; private set; } = true;

    /// <summary>Whether to show explanations after submission.</summary>
    public bool ShowExplanations { get; private set; } = true;

    /// <summary>Maximum number of attempts allowed. Null = unlimited.</summary>
    public int? MaxAttempts { get; private set; }

    /// <summary>Whether this exam is currently published and available.</summary>
    public ExamStatus Status { get; private set; } = ExamStatus.Draft;

    public DateTimeOffset? PublishedAt { get; private set; }

    /// <summary>Optional start date (exam available from).</summary>
    public DateTimeOffset? AvailableFrom { get; private set; }

    /// <summary>Optional end date (exam available until).</summary>
    public DateTimeOffset? AvailableUntil { get; private set; }

    /// <summary>Exam type for categorization.</summary>
    public ExamType Type { get; private set; } = ExamType.Practice;

    /// <summary>FK to Catalog.ExamTrack (cross-module reference).</summary>
    public Guid? ExamTrackId { get; private set; }

    /// <summary>FK to QuestionBank (primary source of questions).</summary>
    public Guid? QuestionBankId { get; private set; }

    public QuestionBank? QuestionBank { get; private set; }

    /// <summary>FK to Catalog.Course (if this exam belongs to a course).</summary>
    public Guid? CourseId { get; private set; }

    public bool IsFeatured { get; private set; }

    public int SortOrder { get; private set; }

    // Navigation — ExamQuestions (the actual questions selected for this exam)
    private readonly List<ExamQuestion> _examQuestions = [];
    public IReadOnlyCollection<ExamQuestion> ExamQuestions => _examQuestions.AsReadOnly();

    // Domain events
    private readonly List<IDomainEvent> _domainEvents = [];
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();
    public void ClearDomainEvents() => _domainEvents.Clear();

    private Exam() { } // EF Core

    public static Exam Create(
        string title,
        string slug,
        int totalQuestions,
        ExamType type = ExamType.Practice,
        string? description = null,
        int? timeLimitMinutes = null,
        int? passingPercentage = null,
        bool shuffleQuestions = true,
        bool shuffleOptions = true,
        bool showAnswersAfterSubmission = true,
        bool showExplanations = true,
        int? maxAttempts = null,
        Guid? examTrackId = null,
        Guid? questionBankId = null,
        Guid? courseId = null)
    {
        var exam = new Exam
        {
            Title = title,
            Slug = slug,
            TotalQuestions = totalQuestions,
            Type = type,
            Description = description,
            TimeLimitMinutes = timeLimitMinutes,
            PassingPercentage = passingPercentage,
            ShuffleQuestions = shuffleQuestions,
            ShuffleOptions = shuffleOptions,
            ShowAnswersAfterSubmission = showAnswersAfterSubmission,
            ShowExplanations = showExplanations,
            MaxAttempts = maxAttempts,
            ExamTrackId = examTrackId,
            QuestionBankId = questionBankId,
            CourseId = courseId
        };

        exam._domainEvents.Add(new AssessmentEvents.ExamCreated(exam.Id, title));
        return exam;
    }

    public void Update(
        string title,
        string slug,
        string? description,
        int totalQuestions,
        int? timeLimitMinutes,
        int? passingPercentage,
        bool shuffleQuestions,
        bool shuffleOptions,
        bool showAnswersAfterSubmission,
        bool showExplanations,
        int? maxAttempts,
        ExamType type,
        Guid? examTrackId,
        Guid? questionBankId,
        Guid? courseId)
    {
        Title = title;
        Slug = slug;
        Description = description;
        TotalQuestions = totalQuestions;
        TimeLimitMinutes = timeLimitMinutes;
        PassingPercentage = passingPercentage;
        ShuffleQuestions = shuffleQuestions;
        ShuffleOptions = shuffleOptions;
        ShowAnswersAfterSubmission = showAnswersAfterSubmission;
        ShowExplanations = showExplanations;
        MaxAttempts = maxAttempts;
        Type = type;
        ExamTrackId = examTrackId;
        QuestionBankId = questionBankId;
        CourseId = courseId;
    }

    public void Publish()
    {
        Status = ExamStatus.Published;
        PublishedAt = DateTimeOffset.UtcNow;
        _domainEvents.Add(new AssessmentEvents.ExamPublished(Id, Title));
    }

    public void Unpublish() => Status = ExamStatus.Draft;

    public void Archive()
    {
        Status = ExamStatus.Archived;
        _domainEvents.Add(new AssessmentEvents.ExamArchived(Id, Title));
    }

    public void SetAvailability(DateTimeOffset? from, DateTimeOffset? until)
    {
        AvailableFrom = from;
        AvailableUntil = until;
    }

    /// <summary>Returns true if the exam is currently available to take.</summary>
    public bool IsAvailable
    {
        get
        {
            if (Status != ExamStatus.Published) return false;
            var now = DateTimeOffset.UtcNow;
            if (AvailableFrom.HasValue && now < AvailableFrom.Value) return false;
            if (AvailableUntil.HasValue && now > AvailableUntil.Value) return false;
            return true;
        }
    }
}

public enum ExamStatus
{
    Draft = 0,
    Published = 1,
    Archived = 2
}

public enum ExamType
{
    Practice = 0,
    Mock = 1,
    ChapterTest = 2,
    FinalExam = 3,
    CustomTest = 4
}
