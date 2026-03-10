using System.Security.Claims;
using FAME.Modules.Enrollment.Features;
using FAME.Modules.Enrollment.Features.Progress;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace FAME.Modules.Enrollment.Endpoints;

public static class ProgressEndpoints
{
    public static void MapProgressEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/progress")
            .WithTags("Course Progress")
            .RequireAuthorization();

        group.MapGet("/my", async (ISender sender, HttpContext ctx) =>
        {
            var studentId = Guid.Parse(ctx.User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var result = await sender.Send(new ListMyProgressQuery(studentId));
            return Results.Ok(result);
        });

        group.MapGet("/my/{courseId:guid}", async (Guid courseId, ISender sender, HttpContext ctx) =>
        {
            var studentId = Guid.Parse(ctx.User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var result = await sender.Send(new GetCourseProgressQuery(studentId, courseId));
            return result.IsSuccess ? Results.Ok(result.Value) : PlanEndpoints.MapError(result.Error);
        });

        group.MapPost("/update", async (UpdateProgressRequest request, ISender sender, HttpContext ctx) =>
        {
            var studentId = Guid.Parse(ctx.User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var result = await sender.Send(new UpdateProgressCommand(studentId, request));
            return result.IsSuccess ? Results.Ok(result.Value) : PlanEndpoints.MapError(result.Error);
        });

        group.MapPost("/complete-lecture", async (
            CompleteLectureRequest request, ISender sender, HttpContext ctx) =>
        {
            var studentId = Guid.Parse(ctx.User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var result = await sender.Send(new CompleteLectureCommand(studentId, request));
            return result.IsSuccess ? Results.Ok(result.Value) : PlanEndpoints.MapError(result.Error);
        });
    }
}
