using FAME.Modules.Catalog.Features;
using FAME.Modules.Catalog.Features.Sections;
using FAME.Modules.Catalog.Features.Lectures;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace FAME.Modules.Catalog.Endpoints;

public static class CourseSectionEndpoints
{
    public static IEndpointRouteBuilder MapCourseSectionEndpoints(this IEndpointRouteBuilder app)
    {
        // ─── Sections (nested under courses) ────────────────
        var sections = app.MapGroup("/api/courses/{courseId:guid}/sections")
            .WithTags("Sections")
            .RequireAuthorization("ContentManagerPolicy");

        sections.MapPost("/", CreateSection)
            .WithName("CreateSection")
            .Produces<SectionDto>(StatusCodes.Status201Created)
            .ProducesValidationProblem();

        sections.MapPut("/{sectionId:guid}", UpdateSection)
            .WithName("UpdateSection")
            .Produces<MessageResponse>()
            .ProducesValidationProblem()
            .Produces(StatusCodes.Status404NotFound);

        sections.MapDelete("/{sectionId:guid}", DeleteSection)
            .WithName("DeleteSection")
            .Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status404NotFound);

        // ─── Lectures (nested under sections) ───────────────
        var lectures = app.MapGroup("/api/sections/{sectionId:guid}/lectures")
            .WithTags("Lectures")
            .RequireAuthorization("ContentManagerPolicy");

        lectures.MapPost("/", CreateLecture)
            .WithName("CreateLecture")
            .Produces<LectureDto>(StatusCodes.Status201Created)
            .ProducesValidationProblem();

        lectures.MapPut("/{lectureId:guid}", UpdateLecture)
            .WithName("UpdateLecture")
            .Produces<MessageResponse>()
            .ProducesValidationProblem()
            .Produces(StatusCodes.Status404NotFound);

        lectures.MapDelete("/{lectureId:guid}", DeleteLecture)
            .WithName("DeleteLecture")
            .Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status404NotFound);

        return app;
    }

    // ─── Section Handlers ───────────────────────────────────

    private static async Task<IResult> CreateSection(
        Guid courseId,
        CreateSectionRequest request,
        IValidator<CreateSectionRequest> validator,
        IMediator mediator)
    {
        var validation = await validator.ValidateAsync(request);
        if (!validation.IsValid)
        {
            return Results.ValidationProblem(validation.ToDictionary());
        }

        var result = await mediator.Send(new CreateSectionCommand(courseId, request));
        return result.IsSuccess
            ? Results.Created($"/api/courses/{courseId}/sections/{result.Value.Id}", result.Value)
            : ExamTrackEndpoints.MapError(result.Error);
    }

    private static async Task<IResult> UpdateSection(
        Guid courseId,
        Guid sectionId,
        UpdateSectionRequest request,
        IValidator<UpdateSectionRequest> validator,
        IMediator mediator)
    {
        var validation = await validator.ValidateAsync(request);
        if (!validation.IsValid)
        {
            return Results.ValidationProblem(validation.ToDictionary());
        }

        var result = await mediator.Send(new UpdateSectionCommand(courseId, sectionId, request));
        return result.IsSuccess
            ? Results.Ok(result.Value)
            : ExamTrackEndpoints.MapError(result.Error);
    }

    private static async Task<IResult> DeleteSection(
        Guid courseId,
        Guid sectionId,
        IMediator mediator)
    {
        var result = await mediator.Send(new DeleteSectionCommand(courseId, sectionId));
        return result.IsSuccess
            ? Results.NoContent()
            : ExamTrackEndpoints.MapError(result.Error);
    }

    // ─── Lecture Handlers ───────────────────────────────────

    private static async Task<IResult> CreateLecture(
        Guid sectionId,
        CreateLectureRequest request,
        IValidator<CreateLectureRequest> validator,
        IMediator mediator)
    {
        var validation = await validator.ValidateAsync(request);
        if (!validation.IsValid)
        {
            return Results.ValidationProblem(validation.ToDictionary());
        }

        var result = await mediator.Send(new CreateLectureCommand(sectionId, request));
        return result.IsSuccess
            ? Results.Created($"/api/sections/{sectionId}/lectures/{result.Value.Id}", result.Value)
            : ExamTrackEndpoints.MapError(result.Error);
    }

    private static async Task<IResult> UpdateLecture(
        Guid sectionId,
        Guid lectureId,
        UpdateLectureRequest request,
        IValidator<UpdateLectureRequest> validator,
        IMediator mediator)
    {
        var validation = await validator.ValidateAsync(request);
        if (!validation.IsValid)
        {
            return Results.ValidationProblem(validation.ToDictionary());
        }

        var result = await mediator.Send(new UpdateLectureCommand(sectionId, lectureId, request));
        return result.IsSuccess
            ? Results.Ok(result.Value)
            : ExamTrackEndpoints.MapError(result.Error);
    }

    private static async Task<IResult> DeleteLecture(
        Guid sectionId,
        Guid lectureId,
        IMediator mediator)
    {
        var result = await mediator.Send(new DeleteLectureCommand(sectionId, lectureId));
        return result.IsSuccess
            ? Results.NoContent()
            : ExamTrackEndpoints.MapError(result.Error);
    }
}
