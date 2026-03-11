using System.Security.Claims;
using FAME.Infrastructure.Persistence;
using FAME.Modules.Assessment.Domain;
using FAME.SharedKernel.Domain;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace FAME.Modules.Assessment.Features.Attempts;

// ── Start Exam Attempt ──────────────────────────────────────────

public sealed record StartExamAttemptCommand(Guid ExamId, Guid StudentId)
    : IRequest<Result<ExamSessionDto>>;

internal sealed class StartExamAttemptHandler(ApplicationDbContext db)
    : IRequestHandler<StartExamAttemptCommand, Result<ExamSessionDto>>
{
    public async Task<Result<ExamSessionDto>> Handle(
        StartExamAttemptCommand command, CancellationToken cancellationToken)
    {
        var exam = await db.Set<Exam>()
            .AsNoTracking()
            .Include(e => e.ExamQuestions.OrderBy(eq => eq.SortOrder))
                .ThenInclude(eq => eq.Question)
                    .ThenInclude(q => q.Options.OrderBy(o => o.SortOrder))
            .FirstOrDefaultAsync(e => e.Id == command.ExamId, cancellationToken);

        if (exam is null)
            return Result<ExamSessionDto>.Failure(Error.NotFound("Exam", command.ExamId));

        if (!exam.IsAvailable)
            return Result<ExamSessionDto>.Failure(Error.Validation("This exam is not currently available."));

        // Check max attempts
        if (exam.MaxAttempts.HasValue)
        {
            var attemptCount = await db.Set<ExamAttempt>()
                .CountAsync(a => a.ExamId == command.ExamId && a.StudentId == command.StudentId, cancellationToken);

            if (attemptCount >= exam.MaxAttempts.Value)
                return Result<ExamSessionDto>.Failure(Error.Validation(
                    $"Maximum attempts ({exam.MaxAttempts.Value}) reached for this exam."));
        }

        // Check for existing in-progress attempt
        var existingAttempt = await db.Set<ExamAttempt>()
            .FirstOrDefaultAsync(a =>
                a.ExamId == command.ExamId &&
                a.StudentId == command.StudentId &&
                a.Status == AttemptStatus.InProgress,
                cancellationToken);

        if (existingAttempt is not null)
        {
            // Return existing session
            return BuildSession(exam, existingAttempt.Id, existingAttempt.StartedAt);
        }

        // Calculate attempt number
        var previousAttempts = await db.Set<ExamAttempt>()
            .CountAsync(a => a.ExamId == command.ExamId && a.StudentId == command.StudentId, cancellationToken);

        var attempt = ExamAttempt.Start(
            command.ExamId, command.StudentId,
            exam.ExamQuestions.Count,
            previousAttempts + 1);

        db.Set<ExamAttempt>().Add(attempt);
        await db.SaveChangesAsync(cancellationToken);

        return BuildSession(exam, attempt.Id, attempt.StartedAt);
    }

    internal static ExamSessionDto BuildSession(Exam exam, Guid attemptId, DateTimeOffset startedAt)
    {
        var questions = exam.ExamQuestions
            .Select(eq => new ExamQuestionDto(
                eq.QuestionId,
                eq.Question.Stem,
                eq.Question.ImageUrl,
                eq.SortOrder,
                eq.Question.Options
                    .Select(o => new ExamOptionDto(o.Id, o.Label, o.Text, o.SortOrder))
                    .ToList()))
            .ToList();

        // Shuffle if configured
        if (exam.ShuffleQuestions)
        {
            var rng = Random.Shared;
            for (int i = questions.Count - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                (questions[i], questions[j]) = (questions[j], questions[i]);
            }
        }

        return new ExamSessionDto(
            attemptId,
            exam.Id,
            exam.Title,
            exam.ExamQuestions.Count,
            exam.TimeLimitMinutes,
            startedAt,
            questions);
    }
}

// ── Submit Answer ───────────────────────────────────────────────

public sealed record SubmitAnswerCommand(Guid AttemptId, SubmitAnswerRequest Request, Guid StudentId)
    : IRequest<Result<AnswerFeedbackDto>>;

internal sealed class SubmitAnswerHandler(ApplicationDbContext db)
    : IRequestHandler<SubmitAnswerCommand, Result<AnswerFeedbackDto>>
{
    public async Task<Result<AnswerFeedbackDto>> Handle(
        SubmitAnswerCommand command, CancellationToken cancellationToken)
    {
        var attempt = await db.Set<ExamAttempt>()
            .Include(a => a.Answers)
            .Include(a => a.Exam)
            .FirstOrDefaultAsync(a => a.Id == command.AttemptId, cancellationToken);

        if (attempt is null)
            return Result<AnswerFeedbackDto>.Failure(Error.NotFound("ExamAttempt", command.AttemptId));

        if (attempt.StudentId != command.StudentId)
            return Result<AnswerFeedbackDto>.Failure(Error.Forbidden("You can only submit answers for your own attempt."));

        if (attempt.Status != AttemptStatus.InProgress)
            return Result<AnswerFeedbackDto>.Failure(Error.Validation("This attempt has already been submitted."));

        var req = command.Request;

        // Verify the selected option is correct
        bool isCorrect = false;
        Guid? correctOptionId = null;
        if (req.SelectedOptionId.HasValue)
        {
            var option = await db.Set<QuestionOption>()
                .AsNoTracking()
                .FirstOrDefaultAsync(o => o.Id == req.SelectedOptionId.Value, cancellationToken);

            if (option is null)
                return Result<AnswerFeedbackDto>.Failure(Error.NotFound("QuestionOption", req.SelectedOptionId.Value));

            isCorrect = option.IsCorrect;
        }

        // Only reveal correct answer if exam allows it (study mode)
        if (attempt.Exam.ShowAnswersAfterSubmission)
        {
            var correct = await db.Set<QuestionOption>()
                .AsNoTracking()
                .Where(o => o.QuestionId == req.QuestionId && o.IsCorrect)
                .Select(o => o.Id)
                .FirstOrDefaultAsync(cancellationToken);
            correctOptionId = correct == Guid.Empty ? null : correct;
        }

        attempt.RecordAnswer(req.QuestionId, req.SelectedOptionId, isCorrect, req.TimeSpentSeconds);
        await db.SaveChangesAsync(cancellationToken);

        return new AnswerFeedbackDto(isCorrect, correctOptionId);
    }
}

// ── Submit Attempt (finish exam) ────────────────────────────────

public sealed record SubmitAttemptCommand(Guid AttemptId, SubmitAttemptRequest? Request, Guid StudentId)
    : IRequest<Result<AttemptDetailDto>>;

internal sealed class SubmitAttemptHandler(ApplicationDbContext db)
    : IRequestHandler<SubmitAttemptCommand, Result<AttemptDetailDto>>
{
    public async Task<Result<AttemptDetailDto>> Handle(
        SubmitAttemptCommand command, CancellationToken cancellationToken)
    {
        var attempt = await db.Set<ExamAttempt>()
            .Include(a => a.Answers)
            .Include(a => a.Exam)
            .FirstOrDefaultAsync(a => a.Id == command.AttemptId, cancellationToken);

        if (attempt is null)
            return Result<AttemptDetailDto>.Failure(Error.NotFound("ExamAttempt", command.AttemptId));

        if (attempt.StudentId != command.StudentId)
            return Result<AttemptDetailDto>.Failure(Error.Forbidden());

        if (attempt.Status != AttemptStatus.InProgress)
            return Result<AttemptDetailDto>.Failure(Error.Validation("This attempt has already been submitted."));

        // Process any remaining answers from the request
        if (command.Request?.Answers is { Count: > 0 })
        {
            foreach (var ans in command.Request.Answers)
            {
                bool isCorrect = false;
                if (ans.SelectedOptionId.HasValue)
                {
                    var option = await db.Set<QuestionOption>()
                        .AsNoTracking()
                        .FirstOrDefaultAsync(o => o.Id == ans.SelectedOptionId.Value, cancellationToken);
                    isCorrect = option?.IsCorrect ?? false;
                }
                attempt.RecordAnswer(ans.QuestionId, ans.SelectedOptionId, isCorrect, ans.TimeSpentSeconds);
            }
        }

        attempt.Submit(attempt.Exam.PassingPercentage);
        await db.SaveChangesAsync(cancellationToken);

        return await GetAttemptDetailAsync(attempt.Id, db, cancellationToken);
    }

    internal static async Task<AttemptDetailDto> GetAttemptDetailAsync(
        Guid attemptId, ApplicationDbContext db, CancellationToken ct)
    {
        var attempt = await db.Set<ExamAttempt>()
            .AsNoTracking()
            .Include(a => a.Exam)
            .Include(a => a.Answers)
                .ThenInclude(ans => ans.Question)
            .Include(a => a.Answers)
                .ThenInclude(ans => ans.SelectedOption)
            .FirstAsync(a => a.Id == attemptId, ct);

        return new AttemptDetailDto(
            attempt.Id,
            attempt.ExamId,
            attempt.Exam.Title,
            attempt.StudentId,
            attempt.StartedAt,
            attempt.SubmittedAt,
            attempt.TimeSpentSeconds,
            attempt.CorrectCount,
            attempt.IncorrectCount,
            attempt.SkippedCount,
            attempt.TotalQuestions,
            attempt.ScorePercentage,
            attempt.Passed,
            attempt.Status.ToString(),
            attempt.AttemptNumber,
            attempt.Answers.Select(a => new AttemptAnswerDto(
                a.Id,
                a.QuestionId,
                a.Question.Stem,
                a.SelectedOptionId,
                a.SelectedOption?.Label,
                a.IsCorrect,
                a.TimeSpentSeconds,
                a.IsFlagged)).ToList());
    }
}

// ── Get Attempt Detail ──────────────────────────────────────────

public sealed record GetAttemptQuery(Guid AttemptId) : IRequest<Result<AttemptDetailDto>>;

internal sealed class GetAttemptHandler(ApplicationDbContext db)
    : IRequestHandler<GetAttemptQuery, Result<AttemptDetailDto>>
{
    public async Task<Result<AttemptDetailDto>> Handle(
        GetAttemptQuery request, CancellationToken cancellationToken)
    {
        var exists = await db.Set<ExamAttempt>()
            .AnyAsync(a => a.Id == request.AttemptId, cancellationToken);

        if (!exists)
            return Result<AttemptDetailDto>.Failure(Error.NotFound("ExamAttempt", request.AttemptId));

        return await SubmitAttemptHandler.GetAttemptDetailAsync(request.AttemptId, db, cancellationToken);
    }
}

// ── List My Attempts ────────────────────────────────────────────

public sealed record ListMyAttemptsQuery(Guid StudentId, Guid? ExamId = null)
    : IRequest<IReadOnlyList<AttemptListDto>>;

internal sealed class ListMyAttemptsHandler(ApplicationDbContext db)
    : IRequestHandler<ListMyAttemptsQuery, IReadOnlyList<AttemptListDto>>
{
    public async Task<IReadOnlyList<AttemptListDto>> Handle(
        ListMyAttemptsQuery request, CancellationToken cancellationToken)
    {
        var query = db.Set<ExamAttempt>()
            .AsNoTracking()
            .Include(a => a.Exam)
            .Where(a => a.StudentId == request.StudentId);

        if (request.ExamId.HasValue)
            query = query.Where(a => a.ExamId == request.ExamId.Value);

        return await query
            .OrderByDescending(a => a.StartedAt)
            .Select(a => new AttemptListDto(
                a.Id,
                a.ExamId,
                a.Exam.Title,
                a.StartedAt,
                a.SubmittedAt,
                a.ScorePercentage,
                a.Passed,
                a.Status.ToString(),
                a.AttemptNumber))
            .ToListAsync(cancellationToken);
    }
}

// ── Resume In-Progress Attempt ──────────────────────────────────

public sealed record ResumeAttemptQuery(Guid AttemptId, Guid StudentId)
    : IRequest<Result<ResumeSessionDto>>;

internal sealed class ResumeAttemptHandler(ApplicationDbContext db)
    : IRequestHandler<ResumeAttemptQuery, Result<ResumeSessionDto>>
{
    public async Task<Result<ResumeSessionDto>> Handle(
        ResumeAttemptQuery request, CancellationToken cancellationToken)
    {
        var attempt = await db.Set<ExamAttempt>()
            .AsNoTracking()
            .Include(a => a.Answers)
            .FirstOrDefaultAsync(a => a.Id == request.AttemptId, cancellationToken);

        if (attempt is null)
            return Result<ResumeSessionDto>.Failure(Error.NotFound("ExamAttempt", request.AttemptId));

        if (attempt.StudentId != request.StudentId)
            return Result<ResumeSessionDto>.Failure(Error.Forbidden());

        if (attempt.Status != AttemptStatus.InProgress)
            return Result<ResumeSessionDto>.Failure(Error.Validation("This attempt is no longer in progress."));

        var exam = await db.Set<Exam>()
            .AsNoTracking()
            .Include(e => e.ExamQuestions.OrderBy(eq => eq.SortOrder))
                .ThenInclude(eq => eq.Question)
                    .ThenInclude(q => q.Options.OrderBy(o => o.SortOrder))
            .FirstOrDefaultAsync(e => e.Id == attempt.ExamId, cancellationToken);

        if (exam is null)
            return Result<ResumeSessionDto>.Failure(Error.NotFound("Exam", attempt.ExamId));

        var session = StartExamAttemptHandler.BuildSession(exam, attempt.Id, attempt.StartedAt);

        var previousAnswers = attempt.Answers
            .Select(a => new PreviousAnswerDto(a.QuestionId, a.SelectedOptionId, a.IsFlagged))
            .ToList();

        return new ResumeSessionDto(session, previousAnswers);
    }
}
