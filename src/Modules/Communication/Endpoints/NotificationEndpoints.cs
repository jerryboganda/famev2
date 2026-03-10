using System.Security.Claims;
using FAME.Modules.Communication.Features.Notifications;
using FAME.SharedKernel.Domain;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace FAME.Modules.Communication.Endpoints;

public static class NotificationEndpoints
{
    public static void MapNotificationEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/notifications")
            .WithTags("Notifications")
            .RequireAuthorization();

        group.MapGet("/", async (bool? unreadOnly, ISender sender, HttpContext ctx) =>
        {
            var userId = Guid.Parse(ctx.User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var result = await sender.Send(new ListMyNotificationsQuery(userId, unreadOnly ?? false));
            return Results.Ok(result);
        });

        group.MapGet("/unread-count", async (ISender sender, HttpContext ctx) =>
        {
            var userId = Guid.Parse(ctx.User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var count = await sender.Send(new GetUnreadCountQuery(userId));
            return Results.Ok(new { count });
        });

        group.MapPost("/{id:guid}/read", async (Guid id, ISender sender, HttpContext ctx) =>
        {
            var userId = Guid.Parse(ctx.User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var result = await sender.Send(new MarkNotificationReadCommand(id, userId));
            return result.IsSuccess ? Results.Ok(result.Value) : MapError(result.Error);
        });

        group.MapPost("/read-all", async (ISender sender, HttpContext ctx) =>
        {
            var userId = Guid.Parse(ctx.User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var count = await sender.Send(new MarkAllReadCommand(userId));
            return Results.Ok(new { markedRead = count });
        });

        group.MapDelete("/{id:guid}", async (Guid id, ISender sender, HttpContext ctx) =>
        {
            var userId = Guid.Parse(ctx.User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var result = await sender.Send(new DeleteNotificationCommand(id, userId));
            return result.IsSuccess ? Results.NoContent() : MapError(result.Error);
        });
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
