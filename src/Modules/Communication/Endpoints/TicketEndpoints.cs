using System.Security.Claims;
using FAME.Modules.Communication.Features;
using FAME.Modules.Communication.Features.Tickets;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace FAME.Modules.Communication.Endpoints;

public static class TicketEndpoints
{
    public static void MapTicketEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/tickets").WithTags("Support Tickets");

        // Student: create ticket
        group.MapPost("/", async (
            CreateTicketRequest request, ISender sender, HttpContext ctx) =>
        {
            var studentId = Guid.Parse(ctx.User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var result = await sender.Send(new CreateTicketCommand(studentId, request));
            return result.IsSuccess
                ? Results.Created($"/api/tickets/{result.Value.Id}", result.Value)
                : NotificationEndpoints.MapError(result.Error);
        }).RequireAuthorization();

        // Student: my tickets
        group.MapGet("/my", async (ISender sender, HttpContext ctx) =>
        {
            var studentId = Guid.Parse(ctx.User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var result = await sender.Send(new ListMyTicketsQuery(studentId));
            return Results.Ok(result);
        }).RequireAuthorization();

        // Get ticket detail (student sees own, admin sees all — enforced at handler or middleware)
        group.MapGet("/{id:guid}", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new GetTicketQuery(id));
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : NotificationEndpoints.MapError(result.Error);
        }).RequireAuthorization();

        // Reply to a ticket
        group.MapPost("/{id:guid}/reply", async (
            Guid id, ReplyTicketRequest request, ISender sender, HttpContext ctx) =>
        {
            var senderId = Guid.Parse(ctx.User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var isStaff = ctx.User.IsInRole("SuperAdmin") || ctx.User.IsInRole("Admin") ||
                          ctx.User.IsInRole("SupportAgent");
            var result = await sender.Send(new ReplyTicketCommand(id, senderId, request.Body, isStaff));
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : NotificationEndpoints.MapError(result.Error);
        }).RequireAuthorization();

        // Admin: list all tickets
        group.MapGet("/", async (string? status, int? pageSize, int? skip, ISender sender) =>
        {
            var result = await sender.Send(
                new ListAllTicketsQuery(status, pageSize ?? 50, skip ?? 0));
            return Results.Ok(result);
        }).RequireAuthorization("AdminPolicy");

        // Admin: assign ticket
        group.MapPost("/{id:guid}/assign", async (
            Guid id, AssignTicketRequest request, ISender sender) =>
        {
            var result = await sender.Send(new AssignTicketCommand(id, request.StaffId));
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : NotificationEndpoints.MapError(result.Error);
        }).RequireAuthorization("AdminPolicy");

        // Admin: resolve ticket
        group.MapPost("/{id:guid}/resolve", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new ResolveTicketCommand(id));
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : NotificationEndpoints.MapError(result.Error);
        }).RequireAuthorization("AdminPolicy");

        // Admin: close ticket
        group.MapPost("/{id:guid}/close", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new CloseTicketCommand(id));
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : NotificationEndpoints.MapError(result.Error);
        }).RequireAuthorization("AdminPolicy");

        // Reopen ticket (student or admin)
        group.MapPost("/{id:guid}/reopen", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new ReopenTicketCommand(id));
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : NotificationEndpoints.MapError(result.Error);
        }).RequireAuthorization();
    }
}
