using FAME.Modules.Communication.Features;
using FAME.Modules.Communication.Features.Announcements;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace FAME.Modules.Communication.Endpoints;

public static class AnnouncementEndpoints
{
    public static void MapAnnouncementEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/announcements").WithTags("Announcements");

        // Public: list active announcements (optionally filtered by audience)
        group.MapGet("/", async (bool? activeOnly, string? audience, ISender sender) =>
        {
            var result = await sender.Send(
                new ListAnnouncementsQuery(activeOnly ?? true, audience));
            return Results.Ok(result);
        });

        group.MapGet("/{id:guid}", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new GetAnnouncementQuery(id));
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : NotificationEndpoints.MapError(result.Error);
        });

        // Admin CRUD
        group.MapPost("/", async (CreateAnnouncementRequest request, ISender sender) =>
        {
            var result = await sender.Send(new CreateAnnouncementCommand(request));
            return result.IsSuccess
                ? Results.Created($"/api/announcements/{result.Value.Id}", result.Value)
                : NotificationEndpoints.MapError(result.Error);
        }).RequireAuthorization("AdminPolicy");

        group.MapPut("/{id:guid}", async (
            Guid id, UpdateAnnouncementRequest request, ISender sender) =>
        {
            var result = await sender.Send(new UpdateAnnouncementCommand(id, request));
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : NotificationEndpoints.MapError(result.Error);
        }).RequireAuthorization("AdminPolicy");

        group.MapPost("/{id:guid}/publish", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new PublishAnnouncementCommand(id));
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : NotificationEndpoints.MapError(result.Error);
        }).RequireAuthorization("AdminPolicy");

        group.MapPost("/{id:guid}/unpublish", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new UnpublishAnnouncementCommand(id));
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : NotificationEndpoints.MapError(result.Error);
        }).RequireAuthorization("AdminPolicy");

        group.MapDelete("/{id:guid}", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new DeleteAnnouncementCommand(id));
            return result.IsSuccess
                ? Results.NoContent()
                : NotificationEndpoints.MapError(result.Error);
        }).RequireAuthorization("AdminPolicy");
    }
}
