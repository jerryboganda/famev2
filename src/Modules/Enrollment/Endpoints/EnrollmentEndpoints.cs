using System.Security.Claims;
using FAME.Modules.Enrollment.Features;
using FAME.Modules.Enrollment.Features.Enrollments;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace FAME.Modules.Enrollment.Endpoints;

public static class StudentEnrollmentEndpoints
{
    public static void MapStudentEnrollmentEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/enrollments")
            .WithTags("Enrollments")
            .RequireAuthorization();

        group.MapPost("/", async (EnrollRequest request, ISender sender, HttpContext ctx) =>
        {
            var studentId = Guid.Parse(ctx.User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var result = await sender.Send(new EnrollStudentCommand(studentId, request));
            return result.IsSuccess
                ? Results.Created($"/api/enrollments/{result.Value.Id}", result.Value)
                : PlanEndpoints.MapError(result.Error);
        });

        group.MapGet("/my", async (ISender sender, HttpContext ctx) =>
        {
            var studentId = Guid.Parse(ctx.User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var result = await sender.Send(new ListMyEnrollmentsQuery(studentId));
            return Results.Ok(result);
        });

        group.MapPost("/{enrollmentId:guid}/cancel", async (
            Guid enrollmentId, string? reason, ISender sender, HttpContext ctx) =>
        {
            var studentId = Guid.Parse(ctx.User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var result = await sender.Send(new CancelEnrollmentCommand(enrollmentId, studentId, reason));
            return result.IsSuccess
                ? Results.Ok(new MessageResponse("Enrollment cancelled."))
                : PlanEndpoints.MapError(result.Error);
        });
    }
}
