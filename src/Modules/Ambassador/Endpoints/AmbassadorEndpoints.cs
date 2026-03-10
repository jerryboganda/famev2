using FAME.Modules.Ambassador.Features;
using FAME.Modules.Ambassador.Features.Referrals;
using FAME.Modules.Ambassador.Features.Conversions;
using FAME.Modules.Ambassador.Features.Commissions;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using System.Security.Claims;

namespace FAME.Modules.Ambassador.Endpoints;

public static class AmbassadorEndpoints
{
    public static void MapAmbassadorEndpoints(this IEndpointRouteBuilder app)
    {
        MapReferralCodeEndpoints(app);
        MapConversionEndpoints(app);
        MapCommissionEndpoints(app);
    }

    private static void MapReferralCodeEndpoints(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/referral-codes").WithTags("Referral Codes");

        // Public: validate a referral code
        group.MapGet("/validate/{code}", async (string code, ISender sender) =>
        {
            var result = await sender.Send(new ValidateReferralCodeQuery(code));
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : MapError(result.Error);
        });

        // Public: record click
        group.MapPost("/click/{code}", async (string code, ISender sender) =>
        {
            var result = await sender.Send(new RecordClickCommand(code));
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : MapError(result.Error);
        });

        // Ambassador: my codes
        group.MapGet("/my", async (ClaimsPrincipal user, ISender sender) =>
        {
            var result = await sender.Send(new ListMyReferralCodesQuery(user));
            return Results.Ok(result);
        }).RequireAuthorization();

        group.MapPost("/", async (CreateReferralCodeRequest request,
            ClaimsPrincipal user, ISender sender) =>
        {
            var result = await sender.Send(new CreateReferralCodeCommand(request, user));
            return result.IsSuccess
                ? Results.Created($"/api/referral-codes/{result.Value.Id}", result.Value)
                : MapError(result.Error);
        }).RequireAuthorization();

        // Admin
        group.MapGet("/", async (Guid? ambassadorId, ISender sender) =>
        {
            var result = await sender.Send(new ListAllReferralCodesQuery(ambassadorId));
            return Results.Ok(result);
        }).RequireAuthorization("AdminPolicy");

        group.MapGet("/{id:guid}", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new GetReferralCodeQuery(id));
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : MapError(result.Error);
        }).RequireAuthorization("AdminPolicy");

        group.MapPut("/{id:guid}", async (Guid id, UpdateReferralCodeRequest request, ISender sender) =>
        {
            var result = await sender.Send(new UpdateReferralCodeCommand(id, request));
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : MapError(result.Error);
        }).RequireAuthorization("AdminPolicy");

        group.MapPost("/{id:guid}/activate", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new ActivateReferralCodeCommand(id));
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : MapError(result.Error);
        }).RequireAuthorization("AdminPolicy");

        group.MapPost("/{id:guid}/disable", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new DisableReferralCodeCommand(id));
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : MapError(result.Error);
        }).RequireAuthorization("AdminPolicy");
    }

    private static void MapConversionEndpoints(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/referral-conversions").WithTags("Referral Conversions")
            .RequireAuthorization("AdminPolicy");

        group.MapGet("/", async (Guid? referralCodeId, string? status, ISender sender) =>
        {
            var result = await sender.Send(new ListConversionsQuery(referralCodeId, status));
            return Results.Ok(result);
        });

        group.MapGet("/{id:guid}", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new GetConversionQuery(id));
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : MapError(result.Error);
        });

        group.MapPost("/", async (CreateConversionRequest request, ISender sender) =>
        {
            var result = await sender.Send(new CreateConversionCommand(request));
            return result.IsSuccess
                ? Results.Created($"/api/referral-conversions/{result.Value.Id}", result.Value)
                : MapError(result.Error);
        });

        group.MapPost("/{id:guid}/qualify", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new QualifyConversionCommand(id));
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : MapError(result.Error);
        });

        group.MapPost("/{id:guid}/reject", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new RejectConversionCommand(id));
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : MapError(result.Error);
        });
    }

    private static void MapCommissionEndpoints(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/commissions").WithTags("Commissions");

        // Ambassador: my commissions
        group.MapGet("/my", async (ClaimsPrincipal user, ISender sender) =>
        {
            var result = await sender.Send(new ListMyCommissionsQuery(user));
            return Results.Ok(result);
        }).RequireAuthorization();

        // Admin
        var admin = app.MapGroup("/api/commissions").WithTags("Commissions")
            .RequireAuthorization("AdminPolicy");

        admin.MapGet("/", async (Guid? ambassadorId, string? status, ISender sender) =>
        {
            var result = await sender.Send(new ListAllCommissionsQuery(ambassadorId, status));
            return Results.Ok(result);
        });

        admin.MapGet("/{id:guid}", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new GetCommissionQuery(id));
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : MapError(result.Error);
        });

        admin.MapPost("/{id:guid}/approve", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new ApproveCommissionCommand(id));
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : MapError(result.Error);
        });

        admin.MapPost("/{id:guid}/pay", async (
            Guid id, MarkCommissionPaidRequest request, ISender sender) =>
        {
            var result = await sender.Send(new MarkCommissionPaidCommand(id, request));
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : MapError(result.Error);
        });

        admin.MapPost("/{id:guid}/cancel", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new CancelCommissionCommand(id));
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
