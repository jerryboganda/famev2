using FAME.Modules.Admin.Features;
using FAME.Modules.Admin.Features.Dashboard;
using FAME.Modules.Admin.Features.Users;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace FAME.Modules.Admin.Endpoints;

public static class AdminEndpoints
{
    public static void MapAdminEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/admin").WithTags("Admin")
            .RequireAuthorization("AdminPolicy");

        // ── Dashboard ──────────────────────────────────────
        group.MapGet("/dashboard/stats", async (ISender sender) =>
        {
            var result = await sender.Send(new GetDashboardStatsQuery());
            return Results.Ok(result);
        });

        // ── User Management ────────────────────────────────
        group.MapGet("/users", async (string? search, string? role, int? take, ISender sender) =>
        {
            var result = await sender.Send(new ListUsersQuery(search, role, take ?? 50));
            return Results.Ok(result);
        });

        group.MapGet("/users/{userId}", async (string userId, ISender sender) =>
        {
            var result = await sender.Send(new GetUserQuery(userId));
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : MapError(result.Error);
        });

        group.MapPost("/users/assign-role", async (AssignRoleRequest request, ISender sender) =>
        {
            var result = await sender.Send(new AssignRoleCommand(request));
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : MapError(result.Error);
        });

        group.MapPost("/users/remove-role", async (RemoveRoleRequest request, ISender sender) =>
        {
            var result = await sender.Send(new RemoveRoleCommand(request));
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : MapError(result.Error);
        });

        group.MapPost("/users/{userId}/lock", async (string userId, ISender sender) =>
        {
            var result = await sender.Send(new LockUserCommand(userId));
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : MapError(result.Error);
        });

        group.MapPost("/users/{userId}/unlock", async (string userId, ISender sender) =>
        {
            var result = await sender.Send(new UnlockUserCommand(userId));
            return result.IsSuccess
                ? Results.Ok(result.Value)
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
