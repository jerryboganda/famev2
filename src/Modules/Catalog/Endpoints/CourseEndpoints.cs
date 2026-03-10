using FAME.Modules.Catalog.Domain;
using FAME.Modules.Catalog.Features;
using FAME.Modules.Catalog.Features.Courses;
using FAME.SharedKernel.Domain;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace FAME.Modules.Catalog.Endpoints;

public static class CourseEndpoints
{
    public static IEndpointRouteBuilder MapCourseEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/courses")
            .WithTags("Courses");

        group.MapGet("/", ListCourses)
            .AllowAnonymous()
            .WithName("ListCourses")
            .Produces<PagedList<CourseListDto>>();

        group.MapGet("/{id:guid}", GetCourse)
            .AllowAnonymous()
            .WithName("GetCourse")
            .Produces<CourseDetailDto>()
            .Produces(StatusCodes.Status404NotFound);

        group.MapGet("/by-slug/{slug}", GetCourseBySlug)
            .AllowAnonymous()
            .WithName("GetCourseBySlug")
            .Produces<CourseDetailDto>()
            .Produces(StatusCodes.Status404NotFound);

        group.MapPost("/", CreateCourse)
            .RequireAuthorization("ContentManagerPolicy")
            .WithName("CreateCourse")
            .Produces<CourseDetailDto>(StatusCodes.Status201Created)
            .ProducesValidationProblem();

        group.MapPut("/{id:guid}", UpdateCourse)
            .RequireAuthorization("ContentManagerPolicy")
            .WithName("UpdateCourse")
            .Produces<MessageResponse>()
            .ProducesValidationProblem()
            .Produces(StatusCodes.Status404NotFound);

        group.MapPost("/{id:guid}/publish", PublishCourse)
            .RequireAuthorization("ContentManagerPolicy")
            .WithName("PublishCourse")
            .Produces<MessageResponse>()
            .Produces(StatusCodes.Status404NotFound);

        group.MapDelete("/{id:guid}", DeleteCourse)
            .RequireAuthorization("AdminPolicy")
            .WithName("DeleteCourse")
            .Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status404NotFound);

        return app;
    }

    private static async Task<IResult> ListCourses(
        Guid? examTrackId,
        CourseStatus? status,
        string? search,
        int? pageSize,
        Guid? after,
        IMediator mediator)
    {
        var result = await mediator.Send(
            new ListCoursesQuery(examTrackId, status, search, pageSize ?? 20, after));
        return result.IsSuccess
            ? Results.Ok(result.Value)
            : ExamTrackEndpoints.MapError(result.Error);
    }

    private static async Task<IResult> GetCourse(
        Guid id,
        IMediator mediator)
    {
        var result = await mediator.Send(new GetCourseQuery(id));
        return result.IsSuccess
            ? Results.Ok(result.Value)
            : ExamTrackEndpoints.MapError(result.Error);
    }

    private static async Task<IResult> GetCourseBySlug(
        string slug,
        IMediator mediator)
    {
        var result = await mediator.Send(new GetCourseBySlugQuery(slug));
        return result.IsSuccess
            ? Results.Ok(result.Value)
            : ExamTrackEndpoints.MapError(result.Error);
    }

    private static async Task<IResult> CreateCourse(
        CreateCourseRequest request,
        IValidator<CreateCourseRequest> validator,
        IMediator mediator)
    {
        var validation = await validator.ValidateAsync(request);
        if (!validation.IsValid)
        {
            return Results.ValidationProblem(validation.ToDictionary());
        }

        var result = await mediator.Send(new CreateCourseCommand(request));
        return result.IsSuccess
            ? Results.Created($"/api/courses/{result.Value.Id}", result.Value)
            : ExamTrackEndpoints.MapError(result.Error);
    }

    private static async Task<IResult> UpdateCourse(
        Guid id,
        UpdateCourseRequest request,
        IValidator<UpdateCourseRequest> validator,
        IMediator mediator)
    {
        var validation = await validator.ValidateAsync(request);
        if (!validation.IsValid)
        {
            return Results.ValidationProblem(validation.ToDictionary());
        }

        var result = await mediator.Send(new UpdateCourseCommand(id, request));
        return result.IsSuccess
            ? Results.Ok(result.Value)
            : ExamTrackEndpoints.MapError(result.Error);
    }

    private static async Task<IResult> PublishCourse(
        Guid id,
        IMediator mediator)
    {
        var result = await mediator.Send(new PublishCourseCommand(id));
        return result.IsSuccess
            ? Results.Ok(result.Value)
            : ExamTrackEndpoints.MapError(result.Error);
    }

    private static async Task<IResult> DeleteCourse(
        Guid id,
        IMediator mediator)
    {
        var result = await mediator.Send(new DeleteCourseCommand(id));
        return result.IsSuccess
            ? Results.NoContent()
            : ExamTrackEndpoints.MapError(result.Error);
    }
}
