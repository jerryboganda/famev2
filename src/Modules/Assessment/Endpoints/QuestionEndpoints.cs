using FAME.Modules.Assessment.Features;
using FAME.Modules.Assessment.Features.Questions;
using FAME.SharedKernel.Domain;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace FAME.Modules.Assessment.Endpoints;

public static class QuestionEndpoints
{
    public static IEndpointRouteBuilder MapQuestionEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/questions")
            .WithTags("Questions")
            .RequireAuthorization("ContentManagerPolicy");

        group.MapGet("/", ListQuestions)
            .WithName("ListQuestions")
            .Produces<PagedList<QuestionListDto>>();

        group.MapGet("/{id:guid}", GetQuestion)
            .WithName("GetQuestion")
            .Produces<QuestionDto>()
            .Produces(StatusCodes.Status404NotFound);

        group.MapPost("/", CreateQuestion)
            .WithName("CreateQuestion")
            .Produces<QuestionDto>(StatusCodes.Status201Created)
            .ProducesValidationProblem();

        group.MapPut("/{id:guid}", UpdateQuestion)
            .WithName("UpdateQuestion")
            .Produces<QuestionDto>()
            .ProducesValidationProblem()
            .Produces(StatusCodes.Status404NotFound);

        group.MapDelete("/{id:guid}", DeleteQuestion)
            .WithName("DeleteQuestion")
            .Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status404NotFound);

        group.MapPost("/{id:guid}/approve", ApproveQuestion)
            .WithName("ApproveQuestion")
            .RequireAuthorization("AdminPolicy")
            .Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status404NotFound);

        return app;
    }

    private static async Task<IResult> ListQuestions(
        Guid? questionBankId,
        string? subject,
        string? topic,
        string? difficulty,
        bool? isApproved,
        string? search,
        Guid? after,
        int pageSize,
        IMediator mediator)
    {
        var result = await mediator.Send(new ListQuestionsQuery(
            questionBankId, subject, topic, difficulty, isApproved, search, after, pageSize));
        return Results.Ok(result);
    }

    private static async Task<IResult> GetQuestion(
        Guid id,
        IMediator mediator)
    {
        var result = await mediator.Send(new GetQuestionQuery(id));
        return result.IsSuccess ? Results.Ok(result.Value) : QuestionBankEndpoints.MapError(result.Error);
    }

    private static async Task<IResult> CreateQuestion(
        CreateQuestionRequest request,
        IValidator<CreateQuestionRequest> validator,
        IMediator mediator)
    {
        var validation = await validator.ValidateAsync(request);
        if (!validation.IsValid)
            return Results.ValidationProblem(validation.ToDictionary());

        var result = await mediator.Send(new CreateQuestionCommand(request));
        return result.IsSuccess
            ? Results.Created($"/api/questions/{result.Value.Id}", result.Value)
            : QuestionBankEndpoints.MapError(result.Error);
    }

    private static async Task<IResult> UpdateQuestion(
        Guid id,
        UpdateQuestionRequest request,
        IValidator<UpdateQuestionRequest> validator,
        IMediator mediator)
    {
        var validation = await validator.ValidateAsync(request);
        if (!validation.IsValid)
            return Results.ValidationProblem(validation.ToDictionary());

        var result = await mediator.Send(new UpdateQuestionCommand(id, request));
        return result.IsSuccess ? Results.Ok(result.Value) : QuestionBankEndpoints.MapError(result.Error);
    }

    private static async Task<IResult> DeleteQuestion(
        Guid id,
        IMediator mediator)
    {
        var result = await mediator.Send(new DeleteQuestionCommand(id));
        return result.IsSuccess ? Results.NoContent() : QuestionBankEndpoints.MapError(result.Error);
    }

    private static async Task<IResult> ApproveQuestion(
        Guid id,
        IMediator mediator)
    {
        var result = await mediator.Send(new ApproveQuestionCommand(id));
        return result.IsSuccess ? Results.NoContent() : QuestionBankEndpoints.MapError(result.Error);
    }
}
