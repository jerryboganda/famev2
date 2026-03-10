using FAME.Modules.Analytics.Features;
using FAME.Modules.Analytics.Features.FeatureFlags;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace FAME.Modules.Analytics.Endpoints;

public static class FeatureFlagEndpoints
{
    public static void MapFeatureFlagEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/feature-flags").WithTags("Feature Flags");

        // Public: check if a feature is enabled
        group.MapGet("/check/{key}", async (string key, ISender sender) =>
        {
            var result = await sender.Send(new CheckFeatureFlagQuery(key));
            return Results.Ok(new { key, isEnabled = result });
        });

        // Admin CRUD
        var admin = group.RequireAuthorization("AdminPolicy");

        admin.MapGet("/", async (ISender sender) =>
        {
            var result = await sender.Send(new ListFeatureFlagsQuery());
            return Results.Ok(result);
        });

        admin.MapGet("/{id:guid}", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new GetFeatureFlagQuery(id));
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : AuditLogEndpoints.MapError(result.Error);
        });

        admin.MapPost("/", async (CreateFeatureFlagRequest request, ISender sender) =>
        {
            var result = await sender.Send(new CreateFeatureFlagCommand(request));
            return result.IsSuccess
                ? Results.Created($"/api/feature-flags/{result.Value.Id}", result.Value)
                : AuditLogEndpoints.MapError(result.Error);
        });

        admin.MapPut("/{id:guid}", async (Guid id, UpdateFeatureFlagRequest request, ISender sender) =>
        {
            var result = await sender.Send(new UpdateFeatureFlagCommand(id, request));
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : AuditLogEndpoints.MapError(result.Error);
        });

        admin.MapPost("/{id:guid}/enable", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new EnableFeatureFlagCommand(id));
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : AuditLogEndpoints.MapError(result.Error);
        });

        admin.MapPost("/{id:guid}/disable", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new DisableFeatureFlagCommand(id));
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : AuditLogEndpoints.MapError(result.Error);
        });

        admin.MapDelete("/{id:guid}", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new DeleteFeatureFlagCommand(id));
            return result.IsSuccess
                ? Results.NoContent()
                : AuditLogEndpoints.MapError(result.Error);
        });
    }
}
