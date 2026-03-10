using FAME.Modules.Assessment.Features;
using FAME.Modules.Assessment.Features.QuestionBanks;
using FAME.SharedKernel.Domain;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace FAME.Modules.Assessment.Endpoints;

public static class QuestionBankEndpoints
{
    public static IEndpointRouteBuilder MapQuestionBankEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/question-banks")
            .WithTags("Question Banks");

        group.MapGet("/", ListQuestionBanks)
            .RequireAuthorization("ContentManagerPolicy")
            .WithName("ListQuestionBanks")
            .Produces<IReadOnlyList<QuestionBankDto>>();

        group.MapGet("/{id:guid}", GetQuestionBank)
            .RequireAuthorization("ContentManagerPolicy")
            .WithName("GetQuestionBank")
            .Produces<QuestionBankDto>()
            .Produces(StatusCodes.Status404NotFound);

        group.MapPost("/", CreateQuestionBank)
            .RequireAuthorization("ContentManagerPolicy")
            .WithName("CreateQuestionBank")
            .Produces<QuestionBankDto>(StatusCodes.Status201Created)
            .ProducesValidationProblem();

        group.MapPut("/{id:guid}", UpdateQuestionBank)
            .RequireAuthorization("ContentManagerPolicy")
            .WithName("UpdateQuestionBank")
            .Produces<QuestionBankDto>()
            .ProducesValidationProblem()
            .Produces(StatusCodes.Status404NotFound);

        group.MapDelete("/{id:guid}", DeleteQuestionBank)
            .RequireAuthorization("AdminPolicy")
            .WithName("DeleteQuestionBank")
            .Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status404NotFound);

        return app;
    }

    private static async Task<IResult> ListQuestionBanks(
        bool includeInactive,
        IMediator mediator)
    {
        var result = await mediator.Send(new ListQuestionBanksQuery(includeInactive));
        return Results.Ok(result);
    }

    private static async Task<IResult> GetQuestionBank(
        Guid id,
        IMediator mediator)
    {
        var result = await mediator.Send(new GetQuestionBankQuery(id));
        return result.IsSuccess ? Results.Ok(result.Value) : MapError(result.Error);
    }

    private static async Task<IResult> CreateQuestionBank(
        CreateQuestionBankRequest request,
        IValidator<CreateQuestionBankRequest> validator,
        IMediator mediator)
    {
        var validation = await validator.ValidateAsync(request);
        if (!validation.IsValid)
            return Results.ValidationProblem(validation.ToDictionary());

        var result = await mediator.Send(new CreateQuestionBankCommand(request));
        return result.IsSuccess
            ? Results.Created($"/api/question-banks/{result.Value.Id}", result.Value)
            : MapError(result.Error);
    }

    private static async Task<IResult> UpdateQuestionBank(
        Guid id,
        UpdateQuestionBankRequest request,
        IValidator<UpdateQuestionBankRequest> validator,
        IMediator mediator)
    {
        var validation = await validator.ValidateAsync(request);
        if (!validation.IsValid)
            return Results.ValidationProblem(validation.ToDictionary());

        var result = await mediator.Send(new UpdateQuestionBankCommand(id, request));
        return result.IsSuccess ? Results.Ok(result.Value) : MapError(result.Error);
    }

    private static async Task<IResult> DeleteQuestionBank(
        Guid id,
        IMediator mediator)
    {
        var result = await mediator.Send(new DeleteQuestionBankCommand(id));
        return result.IsSuccess ? Results.NoContent() : MapError(result.Error);
    }

    internal static IResult MapError(Error error)
    {
        return error.Code switch
        {
            "Validation" => Results.Problem(error.Message, statusCode: 400),
            "Unauthorized" => Results.Problem(error.Message, statusCode: 401),
            "Forbidden" => Results.Problem(error.Message, statusCode: 403),
            "Conflict" => Results.Problem(error.Message, statusCode: 409),
            _ when error.Code.EndsWith(".NotFound", StringComparison.Ordinal)
                => Results.Problem(error.Message, statusCode: 404),
            _ => Results.Problem(error.Message, statusCode: 500)
        };
    }
}
