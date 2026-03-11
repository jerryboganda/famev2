using System.Security.Claims;
using FAME.Modules.Assessment.Features;
using FAME.Modules.Assessment.Features.Attempts;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace FAME.Modules.Assessment.Endpoints;

public static class AttemptEndpoints
{
    public static IEndpointRouteBuilder MapAttemptEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/exam-attempts")
            .WithTags("Exam Attempts")
            .RequireAuthorization();

        group.MapPost("/start", StartExam)
            .WithName("StartExamAttempt")
            .Produces<ExamSessionDto>(StatusCodes.Status201Created)
            .ProducesValidationProblem();

        group.MapPost("/{attemptId:guid}/answer", SubmitAnswer)
            .WithName("SubmitAnswer")
            .Produces<AnswerFeedbackDto>();

        group.MapPost("/{attemptId:guid}/submit", SubmitAttempt)
            .WithName("SubmitAttempt")
            .Produces<AttemptDetailDto>();

        group.MapGet("/{attemptId:guid}", GetAttempt)
            .WithName("GetAttempt")
            .Produces<AttemptDetailDto>()
            .Produces(StatusCodes.Status404NotFound);

        group.MapGet("/{attemptId:guid}/resume", ResumeAttempt)
            .WithName("ResumeAttempt")
            .Produces<ResumeSessionDto>()
            .Produces(StatusCodes.Status404NotFound);

        group.MapGet("/my", ListMyAttempts)
            .WithName("ListMyAttempts")
            .Produces<IReadOnlyList<AttemptListDto>>();

        return app;
    }

    private static async Task<IResult> StartExam(
        StartExamRequest request,
        IValidator<StartExamRequest> validator,
        HttpContext httpContext,
        IMediator mediator)
    {
        var validation = await validator.ValidateAsync(request);
        if (!validation.IsValid)
            return Results.ValidationProblem(validation.ToDictionary());

        var studentId = GetUserId(httpContext);
        if (studentId is null)
            return Results.Problem("User not authenticated.", statusCode: 401);

        var result = await mediator.Send(new StartExamAttemptCommand(request.ExamId, studentId.Value));
        return result.IsSuccess
            ? Results.Created($"/api/exam-attempts/{result.Value.AttemptId}", result.Value)
            : QuestionBankEndpoints.MapError(result.Error);
    }

    private static async Task<IResult> SubmitAnswer(
        Guid attemptId,
        SubmitAnswerRequest request,
        IValidator<SubmitAnswerRequest> validator,
        HttpContext httpContext,
        IMediator mediator)
    {
        var validation = await validator.ValidateAsync(request);
        if (!validation.IsValid)
            return Results.ValidationProblem(validation.ToDictionary());

        var studentId = GetUserId(httpContext);
        if (studentId is null)
            return Results.Problem("User not authenticated.", statusCode: 401);

        var result = await mediator.Send(new SubmitAnswerCommand(attemptId, request, studentId.Value));
        return result.IsSuccess ? Results.Ok(result.Value) : QuestionBankEndpoints.MapError(result.Error);
    }

    private static async Task<IResult> SubmitAttempt(
        Guid attemptId,
        SubmitAttemptRequest? request,
        HttpContext httpContext,
        IMediator mediator)
    {
        var studentId = GetUserId(httpContext);
        if (studentId is null)
            return Results.Problem("User not authenticated.", statusCode: 401);

        var result = await mediator.Send(new SubmitAttemptCommand(attemptId, request, studentId.Value));
        return result.IsSuccess ? Results.Ok(result.Value) : QuestionBankEndpoints.MapError(result.Error);
    }

    private static async Task<IResult> GetAttempt(
        Guid attemptId,
        IMediator mediator)
    {
        var result = await mediator.Send(new GetAttemptQuery(attemptId));
        return result.IsSuccess ? Results.Ok(result.Value) : QuestionBankEndpoints.MapError(result.Error);
    }

    private static async Task<IResult> ResumeAttempt(
        Guid attemptId,
        HttpContext httpContext,
        IMediator mediator)
    {
        var studentId = GetUserId(httpContext);
        if (studentId is null)
            return Results.Problem("User not authenticated.", statusCode: 401);

        var result = await mediator.Send(new ResumeAttemptQuery(attemptId, studentId.Value));
        return result.IsSuccess ? Results.Ok(result.Value) : QuestionBankEndpoints.MapError(result.Error);
    }

    private static async Task<IResult> ListMyAttempts(
        Guid? examId,
        HttpContext httpContext,
        IMediator mediator)
    {
        var studentId = GetUserId(httpContext);
        if (studentId is null)
            return Results.Problem("User not authenticated.", statusCode: 401);

        var result = await mediator.Send(new ListMyAttemptsQuery(studentId.Value, examId));
        return Results.Ok(result);
    }

    private static Guid? GetUserId(HttpContext httpContext)
    {
        var sub = httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(sub, out var id) ? id : null;
    }
}
