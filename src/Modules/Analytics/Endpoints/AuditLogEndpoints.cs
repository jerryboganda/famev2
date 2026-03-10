using FAME.Modules.Analytics.Features;
using FAME.Modules.Analytics.Features.AuditLogs;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using System.Security.Claims;

namespace FAME.Modules.Analytics.Endpoints;

public static class AuditLogEndpoints
{
    public static void MapAuditLogEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/audit-logs").WithTags("Audit Logs")
            .RequireAuthorization("AdminPolicy");

        group.MapGet("/", async (
            Guid? userId, string? entityType, string? action,
            DateTimeOffset? from, DateTimeOffset? to, int? take,
            ISender sender) =>
        {
            var result = await sender.Send(
                new ListAuditLogsQuery(userId, entityType, action, from, to, take ?? 100));
            return Results.Ok(result);
        });

        group.MapGet("/{id:guid}", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new GetAuditLogQuery(id));
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : MapError(result.Error);
        });

        group.MapPost("/", async (CreateAuditLogRequest request,
            ClaimsPrincipal user, HttpContext context, ISender sender) =>
        {
            var ip = context.Connection.RemoteIpAddress?.ToString();
            var ua = context.Request.Headers.UserAgent.ToString();
            var result = await sender.Send(
                new CreateAuditLogCommand(request, user, ip, ua));
            return result.IsSuccess
                ? Results.Created($"/api/audit-logs/{result.Value.Id}", result.Value)
                : MapError(result.Error);
        });
    }

    internal static IResult MapError(FAME.SharedKernel.Domain.Error error)
    {
        if (error.Code == "Validation") return Results.BadRequest(new { error = error.Message });
        if (error.Code == "Conflict") return Results.Conflict(new { error = error.Message });
        if (error.Code.EndsWith(".NotFound", StringComparison.Ordinal)) return Results.NotFound(new { error = error.Message });
        return Results.UnprocessableEntity(new { error = error.Message });
    }
}
