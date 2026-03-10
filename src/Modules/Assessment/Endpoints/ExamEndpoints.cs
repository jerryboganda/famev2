using FAME.Modules.Assessment.Features;
using FAME.Modules.Assessment.Features.Exams;
using FAME.SharedKernel.Domain;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace FAME.Modules.Assessment.Endpoints;

public static class ExamEndpoints
{
    public static IEndpointRouteBuilder MapExamEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/exams")
            .WithTags("Exams");

        group.MapGet("/", ListExams)
            .AllowAnonymous()
            .WithName("ListExams")
            .Produces<PagedList<ExamListDto>>();

        group.MapGet("/{id:guid}", GetExam)
            .AllowAnonymous()
            .WithName("GetExam")
            .Produces<ExamDetailDto>()
            .Produces(StatusCodes.Status404NotFound);

        group.MapGet("/by-slug/{slug}", GetExamBySlug)
            .AllowAnonymous()
            .WithName("GetExamBySlug")
            .Produces<ExamDetailDto>()
            .Produces(StatusCodes.Status404NotFound);

        group.MapPost("/", CreateExam)
            .RequireAuthorization("ContentManagerPolicy")
            .WithName("CreateExam")
            .Produces<ExamDetailDto>(StatusCodes.Status201Created)
            .ProducesValidationProblem();

        group.MapPut("/{id:guid}", UpdateExam)
            .RequireAuthorization("ContentManagerPolicy")
            .WithName("UpdateExam")
            .Produces<ExamDetailDto>()
            .ProducesValidationProblem()
            .Produces(StatusCodes.Status404NotFound);

        group.MapPost("/{id:guid}/publish", PublishExam)
            .RequireAuthorization("ContentManagerPolicy")
            .WithName("PublishExam")
            .Produces<ExamDetailDto>()
            .Produces(StatusCodes.Status404NotFound);

        group.MapDelete("/{id:guid}", DeleteExam)
            .RequireAuthorization("AdminPolicy")
            .WithName("DeleteExam")
            .Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status404NotFound);

        return app;
    }

    private static async Task<IResult> ListExams(
        Guid? examTrackId,
        string? status,
        string? type,
        string? search,
        Guid? after,
        int pageSize,
        IMediator mediator)
    {
        var result = await mediator.Send(new ListExamsQuery(examTrackId, status, type, search, after, pageSize));
        return Results.Ok(result);
    }

    private static async Task<IResult> GetExam(Guid id, IMediator mediator)
    {
        var result = await mediator.Send(new GetExamQuery(id));
        return result.IsSuccess ? Results.Ok(result.Value) : QuestionBankEndpoints.MapError(result.Error);
    }

    private static async Task<IResult> GetExamBySlug(string slug, IMediator mediator)
    {
        var result = await mediator.Send(new GetExamBySlugQuery(slug));
        return result.IsSuccess ? Results.Ok(result.Value) : QuestionBankEndpoints.MapError(result.Error);
    }

    private static async Task<IResult> CreateExam(
        CreateExamRequest request,
        IValidator<CreateExamRequest> validator,
        IMediator mediator)
    {
        var validation = await validator.ValidateAsync(request);
        if (!validation.IsValid)
            return Results.ValidationProblem(validation.ToDictionary());

        var result = await mediator.Send(new CreateExamCommand(request));
        return result.IsSuccess
            ? Results.Created($"/api/exams/{result.Value.Id}", result.Value)
            : QuestionBankEndpoints.MapError(result.Error);
    }

    private static async Task<IResult> UpdateExam(
        Guid id,
        UpdateExamRequest request,
        IValidator<UpdateExamRequest> validator,
        IMediator mediator)
    {
        var validation = await validator.ValidateAsync(request);
        if (!validation.IsValid)
            return Results.ValidationProblem(validation.ToDictionary());

        var result = await mediator.Send(new UpdateExamCommand(id, request));
        return result.IsSuccess ? Results.Ok(result.Value) : QuestionBankEndpoints.MapError(result.Error);
    }

    private static async Task<IResult> PublishExam(Guid id, IMediator mediator)
    {
        var result = await mediator.Send(new PublishExamCommand(id));
        return result.IsSuccess ? Results.Ok(result.Value) : QuestionBankEndpoints.MapError(result.Error);
    }

    private static async Task<IResult> DeleteExam(Guid id, IMediator mediator)
    {
        var result = await mediator.Send(new DeleteExamCommand(id));
        return result.IsSuccess ? Results.NoContent() : QuestionBankEndpoints.MapError(result.Error);
    }
}
