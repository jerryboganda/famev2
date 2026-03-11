namespace FAME.Modules.Assessment.Features;

// ── Question Bank DTOs ─────────────────────────────────────────

public sealed record QuestionBankDto(
    Guid Id,
    string Name,
    string Slug,
    string? Description,
    Guid? ExamTrackId,
    bool IsActive,
    int SortOrder,
    int QuestionCount);

public sealed record CreateQuestionBankRequest(
    string Name,
    string Slug,
    string? Description,
    Guid? ExamTrackId,
    int SortOrder = 0);

public sealed record UpdateQuestionBankRequest(
    string Name,
    string Slug,
    string? Description,
    Guid? ExamTrackId,
    int SortOrder = 0);

// ── Question DTOs ──────────────────────────────────────────────

public sealed record QuestionDto(
    Guid Id,
    string Stem,
    string? Explanation,
    string? ImageUrl,
    string Difficulty,
    string? Subject,
    string? Topic,
    int? Year,
    bool IsApproved,
    bool IsActive,
    int SortOrder,
    Guid QuestionBankId,
    IReadOnlyList<QuestionOptionDto> Options,
    IReadOnlyList<string> Tags);

/// <summary>Lightweight question DTO for list views (no explanation or options).</summary>
public sealed record QuestionListDto(
    Guid Id,
    string Stem,
    string Difficulty,
    string? Subject,
    string? Topic,
    int? Year,
    bool IsApproved,
    bool IsActive,
    int OptionCount);

public sealed record QuestionOptionDto(
    Guid Id,
    string Label,
    string Text,
    bool IsCorrect,
    string? Explanation,
    int SortOrder);

/// <summary>Option DTO for exam taking (no IsCorrect or Explanation).</summary>
public sealed record ExamOptionDto(
    Guid Id,
    string Label,
    string Text,
    int SortOrder);

public sealed record CreateQuestionRequest(
    string Stem,
    Guid QuestionBankId,
    string? Explanation,
    string? ImageUrl,
    string Difficulty = "Medium",
    string? Subject = null,
    string? Topic = null,
    int? Year = null,
    int SortOrder = 0,
    List<CreateOptionRequest>? Options = null,
    List<string>? Tags = null);

public sealed record UpdateQuestionRequest(
    string Stem,
    string? Explanation,
    string? ImageUrl,
    string Difficulty = "Medium",
    string? Subject = null,
    string? Topic = null,
    int? Year = null,
    int SortOrder = 0,
    List<CreateOptionRequest>? Options = null,
    List<string>? Tags = null);

public sealed record CreateOptionRequest(
    string Label,
    string Text,
    bool IsCorrect,
    string? Explanation = null);

// ── Exam DTOs ──────────────────────────────────────────────────

public sealed record ExamListDto(
    Guid Id,
    string Title,
    string Slug,
    string? Description,
    int TotalQuestions,
    int? TimeLimitMinutes,
    int? PassingPercentage,
    string Status,
    string Type,
    Guid? ExamTrackId,
    Guid? CourseId,
    bool IsFeatured,
    bool IsAvailable);

public sealed record ExamDetailDto(
    Guid Id,
    string Title,
    string Slug,
    string? Description,
    int TotalQuestions,
    int? TimeLimitMinutes,
    int? PassingPercentage,
    bool ShuffleQuestions,
    bool ShuffleOptions,
    bool ShowAnswersAfterSubmission,
    bool ShowExplanations,
    int? MaxAttempts,
    string Status,
    string Type,
    DateTimeOffset? PublishedAt,
    DateTimeOffset? AvailableFrom,
    DateTimeOffset? AvailableUntil,
    Guid? ExamTrackId,
    Guid? QuestionBankId,
    Guid? CourseId,
    bool IsFeatured,
    bool IsAvailable,
    int QuestionCount);

public sealed record CreateExamRequest(
    string Title,
    string Slug,
    int TotalQuestions,
    string Type = "Practice",
    string? Description = null,
    int? TimeLimitMinutes = null,
    int? PassingPercentage = null,
    bool ShuffleQuestions = true,
    bool ShuffleOptions = true,
    bool ShowAnswersAfterSubmission = true,
    bool ShowExplanations = true,
    int? MaxAttempts = null,
    Guid? ExamTrackId = null,
    Guid? QuestionBankId = null,
    Guid? CourseId = null);

public sealed record UpdateExamRequest(
    string Title,
    string Slug,
    int TotalQuestions,
    string Type = "Practice",
    string? Description = null,
    int? TimeLimitMinutes = null,
    int? PassingPercentage = null,
    bool ShuffleQuestions = true,
    bool ShuffleOptions = true,
    bool ShowAnswersAfterSubmission = true,
    bool ShowExplanations = true,
    int? MaxAttempts = null,
    Guid? ExamTrackId = null,
    Guid? QuestionBankId = null,
    Guid? CourseId = null);

// ── Exam Attempt DTOs ──────────────────────────────────────────

public sealed record AttemptListDto(
    Guid Id,
    Guid ExamId,
    string ExamTitle,
    DateTimeOffset StartedAt,
    DateTimeOffset? SubmittedAt,
    decimal ScorePercentage,
    bool? Passed,
    string Status,
    int AttemptNumber);

public sealed record AttemptDetailDto(
    Guid Id,
    Guid ExamId,
    string ExamTitle,
    Guid StudentId,
    DateTimeOffset StartedAt,
    DateTimeOffset? SubmittedAt,
    int? TimeSpentSeconds,
    int CorrectCount,
    int IncorrectCount,
    int SkippedCount,
    int TotalQuestions,
    decimal ScorePercentage,
    bool? Passed,
    string Status,
    int AttemptNumber,
    IReadOnlyList<AttemptAnswerDto> Answers);

public sealed record AttemptAnswerDto(
    Guid Id,
    Guid QuestionId,
    string QuestionStem,
    Guid? SelectedOptionId,
    string? SelectedOptionLabel,
    bool IsCorrect,
    int TimeSpentSeconds,
    bool IsFlagged);

/// <summary>Request to start an exam attempt.</summary>
public sealed record StartExamRequest(Guid ExamId);

/// <summary>Request to submit an answer during an exam attempt.</summary>
public sealed record SubmitAnswerRequest(
    Guid QuestionId,
    Guid? SelectedOptionId,
    int TimeSpentSeconds = 0);

/// <summary>Feedback returned after submitting an answer.</summary>
public sealed record AnswerFeedbackDto(
    bool IsCorrect,
    Guid? CorrectOptionId);

/// <summary>Request to submit the entire exam attempt.</summary>
public sealed record SubmitAttemptRequest(
    List<SubmitAnswerRequest>? Answers = null);

/// <summary>Exam question for taking (no correct answer revealed).</summary>
public sealed record ExamQuestionDto(
    Guid QuestionId,
    string Stem,
    string? ImageUrl,
    int SortOrder,
    IReadOnlyList<ExamOptionDto> Options);

/// <summary>
/// The complete exam session payload sent to the student when they start.
/// </summary>
public sealed record ExamSessionDto(
    Guid AttemptId,
    Guid ExamId,
    string ExamTitle,
    int TotalQuestions,
    int? TimeLimitMinutes,
    DateTimeOffset StartedAt,
    IReadOnlyList<ExamQuestionDto> Questions);

/// <summary>
/// Session resume payload including previously submitted answers.
/// </summary>
public sealed record ResumeSessionDto(
    ExamSessionDto Session,
    IReadOnlyList<PreviousAnswerDto> PreviousAnswers);

public sealed record PreviousAnswerDto(
    Guid QuestionId,
    Guid? SelectedOptionId,
    bool IsFlagged);

public sealed record MessageResponse(string Message);
