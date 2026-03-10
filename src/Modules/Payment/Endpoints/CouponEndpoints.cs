using FAME.Modules.Payment.Features;
using FAME.Modules.Payment.Features.Coupons;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace FAME.Modules.Payment.Endpoints;

public static class CouponEndpoints
{
    public static void MapCouponEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/coupons").WithTags("Coupons");

        // Validate coupon (public, used during checkout)
        group.MapPost("/validate", async (ValidateCouponRequest request, ISender sender) =>
        {
            var result = await sender.Send(new ValidateCouponQuery(request));
            return Results.Ok(result);
        }).RequireAuthorization();

        // Admin CRUD
        group.MapGet("/", async (bool? includeInactive, ISender sender) =>
        {
            var result = await sender.Send(new ListCouponsQuery(includeInactive ?? false));
            return Results.Ok(result);
        }).RequireAuthorization("AdminPolicy");

        group.MapGet("/{id:guid}", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new GetCouponQuery(id));
            return result.IsSuccess ? Results.Ok(result.Value) : OrderEndpoints.MapError(result.Error);
        }).RequireAuthorization("AdminPolicy");

        group.MapPost("/", async (CreateCouponRequest request, ISender sender) =>
        {
            var result = await sender.Send(new CreateCouponCommand(request));
            return result.IsSuccess
                ? Results.Created($"/api/coupons/{result.Value.Id}", result.Value)
                : OrderEndpoints.MapError(result.Error);
        }).RequireAuthorization("AdminPolicy");

        group.MapPut("/{id:guid}", async (Guid id, UpdateCouponRequest request, ISender sender) =>
        {
            var result = await sender.Send(new UpdateCouponCommand(id, request));
            return result.IsSuccess ? Results.Ok(result.Value) : OrderEndpoints.MapError(result.Error);
        }).RequireAuthorization("AdminPolicy");

        group.MapDelete("/{id:guid}", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new DeleteCouponCommand(id));
            return result.IsSuccess ? Results.NoContent() : OrderEndpoints.MapError(result.Error);
        }).RequireAuthorization("AdminPolicy");
    }
}
