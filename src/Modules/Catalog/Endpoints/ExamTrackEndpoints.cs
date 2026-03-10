using FAME.Modules.Catalog.Domain;
using FAME.Modules.Catalog.Features;
using FAME.Modules.Catalog.Features.ExamTracks;
using FAME.SharedKernel.Domain;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace FAME.Modules.Catalog.Endpoints;

public static class ExamTrackEndpoints
{
    public static IEndpointRouteBuilder MapExamTrackEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/exam-tracks")
            .WithTags("Exam Tracks");

        group.MapGet("/", ListExamTracks)
            .AllowAnonymous()
            .WithName("ListExamTracks")
            .Produces<IReadOnlyList<ExamTrackDto>>();

        group.MapGet("/{id:guid}", GetExamTrack)
            .AllowAnonymous()
            .WithName("GetExamTrack")
            .Produces<ExamTrackDto>()
            .Produces(StatusCodes.Status404NotFound);

        group.MapPost("/", CreateExamTrack)
            .RequireAuthorization("AdminPolicy")
            .WithName("CreateExamTrack")
            .Produces<ExamTrackDto>(StatusCodes.Status201Created)
            .ProducesValidationProblem()
            .Produces(StatusCodes.Status409Conflict);

        group.MapPut("/{id:guid}", UpdateExamTrack)
            .RequireAuthorization("AdminPolicy")
            .WithName("UpdateExamTrack")
            .Produces<ExamTrackDto>()
            .ProducesValidationProblem()
            .Produces(StatusCodes.Status404NotFound);

        group.MapDelete("/{id:guid}", DeleteExamTrack)
            .RequireAuthorization("AdminPolicy")
            .WithName("DeleteExamTrack")
            .Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status404NotFound);

        return app;
    }

    private static async Task<IResult> ListExamTracks(
        bool? includeInactive,
        IMediator mediator)
    {
        var result = await mediator.Send(new ListExamTracksQuery(includeInactive ?? false));
        return result.IsSuccess
            ? Results.Ok(result.Value)
            : MapError(result.Error);
    }

    private static async Task<IResult> GetExamTrack(
        Guid id,
        IMediator mediator)
    {
        var result = await mediator.Send(new GetExamTrackQuery(id));
        return result.IsSuccess
            ? Results.Ok(result.Value)
            : MapError(result.Error);
    }

    private static async Task<IResult> CreateExamTrack(
        CreateExamTrackRequest request,
        IValidator<CreateExamTrackRequest> validator,
        IMediator mediator)
    {
        var validation = await validator.ValidateAsync(request);
        if (!validation.IsValid)
        {
            return Results.ValidationProblem(validation.ToDictionary());
        }

        var result = await mediator.Send(new CreateExamTrackCommand(request));
        return result.IsSuccess
            ? Results.Created($"/api/exam-tracks/{result.Value.Id}", result.Value)
            : MapError(result.Error);
    }

    private static async Task<IResult> UpdateExamTrack(
        Guid id,
        UpdateExamTrackRequest request,
        IValidator<UpdateExamTrackRequest> validator,
        IMediator mediator)
    {
        var validation = await validator.ValidateAsync(request);
        if (!validation.IsValid)
        {
            return Results.ValidationProblem(validation.ToDictionary());
        }

        var result = await mediator.Send(new UpdateExamTrackCommand(id, request));
        return result.IsSuccess
            ? Results.Ok(result.Value)
            : MapError(result.Error);
    }

    private static async Task<IResult> DeleteExamTrack(
        Guid id,
        IMediator mediator)
    {
        var result = await mediator.Send(new DeleteExamTrackCommand(id));
        return result.IsSuccess
            ? Results.NoContent()
            : MapError(result.Error);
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
