using System.Security.Claims;
using FAME.Modules.Payment.Domain;
using FAME.Modules.Payment.Features;
using FAME.Modules.Payment.Features.Orders;
using FAME.SharedKernel.Domain;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace FAME.Modules.Payment.Endpoints;

public static class OrderEndpoints
{
    public static void MapOrderEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/orders").WithTags("Payment Orders");

        // Student creates an order
        group.MapPost("/", async (CreateOrderRequest request, ISender sender, HttpContext ctx) =>
        {
            var studentId = Guid.Parse(ctx.User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var result = await sender.Send(new CreateOrderCommand(studentId, request));
            return result.IsSuccess
                ? Results.Created($"/api/orders/{result.Value.Id}", result.Value)
                : MapError(result.Error);
        }).RequireAuthorization();

        // Initiate payment for an order (starts gateway flow)
        group.MapPost("/{id:guid}/pay", async (Guid id, InitiatePaymentRequest? request, ISender sender, HttpContext ctx) =>
        {
            var studentId = Guid.Parse(ctx.User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var result = await sender.Send(new InitiatePaymentCommand(id, studentId, request?.ReturnUrl));
            return result.IsSuccess ? Results.Ok(result.Value) : MapError(result.Error);
        }).RequireAuthorization();

        // Get specific order
        group.MapGet("/{id:guid}", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new GetOrderQuery(id));
            return result.IsSuccess ? Results.Ok(result.Value) : MapError(result.Error);
        }).RequireAuthorization();

        // My orders
        group.MapGet("/my", async (ISender sender, HttpContext ctx) =>
        {
            var studentId = Guid.Parse(ctx.User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var result = await sender.Send(new ListMyOrdersQuery(studentId));
            return Results.Ok(result);
        }).RequireAuthorization();

        // Admin: list all orders
        group.MapGet("/", async (string? status, int? pageSize, int? skip, ISender sender) =>
        {
            OrderStatus? orderStatus = null;
            if (!string.IsNullOrEmpty(status) && Enum.TryParse<OrderStatus>(status, true, out var parsed))
                orderStatus = parsed;

            var result = await sender.Send(new ListOrdersQuery(orderStatus, pageSize ?? 50, skip ?? 0));
            return Results.Ok(result);
        }).RequireAuthorization("AdminPolicy");

        // Confirm payment (admin or webhook)
        group.MapPost("/{id:guid}/confirm", async (
            Guid id, ConfirmPaymentRequest request, ISender sender) =>
        {
            var result = await sender.Send(new ConfirmPaymentCommand(id, request));
            return result.IsSuccess ? Results.Ok(result.Value) : MapError(result.Error);
        }).RequireAuthorization("AdminPolicy");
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
