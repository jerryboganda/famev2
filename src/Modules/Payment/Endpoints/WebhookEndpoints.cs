using FAME.Infrastructure.Persistence;
using FAME.Modules.Payment.Domain;
using FAME.Modules.Payment.Gateways;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace FAME.Modules.Payment.Endpoints;

/// <summary>
/// Webhook endpoints for payment gateway callbacks.
/// These are unauthenticated — each gateway verifies its own signature.
/// </summary>
public static partial class WebhookEndpoints
{
    public static void MapWebhookEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/webhooks").WithTags("Payment Webhooks");

        group.MapPost("/stripe", HandleStripeWebhook).AllowAnonymous();
        group.MapPost("/jazzcash", HandleJazzCashWebhook).AllowAnonymous();
        group.MapPost("/easypaisa", HandleEasypaisaWebhook).AllowAnonymous();
    }

    private static async Task<IResult> HandleStripeWebhook(
        HttpContext ctx,
        IPaymentGatewayFactory gatewayFactory,
        ApplicationDbContext db,
        ILogger<WebhookEndpointLogger> logger)
    {
        var gateway = gatewayFactory.GetGateway(PaymentGateway.Stripe);
        var signature = ctx.Request.Headers["Stripe-Signature"].FirstOrDefault();

        using var reader = new StreamReader(ctx.Request.Body);
        var payload = await reader.ReadToEndAsync();

        return await ProcessWebhook(gateway, payload, signature, db, logger, "Stripe");
    }

    private static async Task<IResult> HandleJazzCashWebhook(
        HttpContext ctx,
        IPaymentGatewayFactory gatewayFactory,
        ApplicationDbContext db,
        ILogger<WebhookEndpointLogger> logger)
    {
        var gateway = gatewayFactory.GetGateway(PaymentGateway.JazzCash);

        using var reader = new StreamReader(ctx.Request.Body);
        var payload = await reader.ReadToEndAsync();

        return await ProcessWebhook(gateway, payload, signature: null, db, logger, "JazzCash");
    }

    private static async Task<IResult> HandleEasypaisaWebhook(
        HttpContext ctx,
        IPaymentGatewayFactory gatewayFactory,
        ApplicationDbContext db,
        ILogger<WebhookEndpointLogger> logger)
    {
        var gateway = gatewayFactory.GetGateway(PaymentGateway.Easypaisa);

        using var reader = new StreamReader(ctx.Request.Body);
        var payload = await reader.ReadToEndAsync();

        return await ProcessWebhook(gateway, payload, signature: null, db, logger, "Easypaisa");
    }

    private static async Task<IResult> ProcessWebhook(
        IPaymentGateway gateway,
        string payload,
        string? signature,
        ApplicationDbContext db,
        ILogger<WebhookEndpointLogger> logger,
        string gatewayName)
    {
        WebhookResult result;

        try
        {
            result = await gateway.HandleWebhookAsync(payload, signature);
        }
#pragma warning disable CA1031 // Webhooks must never throw — always return 200 to prevent retries
        catch (Exception ex)
#pragma warning restore CA1031
        {
            LogWebhookException(logger, gatewayName, ex);
            return Results.Ok(new { status = "error", message = "Webhook processing failed" });
        }

        if (!result.IsValid)
        {
            LogWebhookInvalid(logger, gatewayName, result.RawResponse ?? "empty");
            return Results.Ok(new { status = "invalid" });
        }

        if (string.IsNullOrEmpty(result.OrderNumber))
        {
            LogWebhookNoOrder(logger, gatewayName);
            return Results.Ok(new { status = "no_order" });
        }

        var order = await db.Set<PaymentOrder>()
            .FirstOrDefaultAsync(o => o.OrderNumber == result.OrderNumber);

        if (order is null)
        {
            LogWebhookOrderNotFound(logger, gatewayName, result.OrderNumber);
            return Results.Ok(new { status = "order_not_found" });
        }

        if (order.Status is OrderStatus.Completed or OrderStatus.Refunded or OrderStatus.Cancelled)
        {
            LogWebhookAlreadyProcessed(logger, gatewayName, order.OrderNumber, order.Status.ToString());
            return Results.Ok(new { status = "already_processed" });
        }

        if (result.IsPaymentCompleted)
        {
            order.MarkCompleted(result.GatewayTransactionId, result.RawResponse);
            LogWebhookCompleted(logger, gatewayName, order.OrderNumber);
        }
        else if (result.IsPaymentFailed)
        {
            order.MarkFailed(result.FailureReason ?? "Payment failed", result.RawResponse);
            LogWebhookFailed(logger, gatewayName, order.OrderNumber, result.FailureReason ?? "unknown");
        }
        else
        {
            order.MarkProcessing(result.GatewayTransactionId);
        }

        await db.SaveChangesAsync();
        return Results.Ok(new { status = "processed", orderNumber = order.OrderNumber });
    }

    [LoggerMessage(Level = LogLevel.Error, Message = "[WEBHOOK:{GatewayName}] Exception processing webhook")]
    private static partial void LogWebhookException(ILogger logger, string gatewayName, Exception ex);

    [LoggerMessage(Level = LogLevel.Warning, Message = "[WEBHOOK:{GatewayName}] Invalid webhook: {Response}")]
    private static partial void LogWebhookInvalid(ILogger logger, string gatewayName, string response);

    [LoggerMessage(Level = LogLevel.Warning, Message = "[WEBHOOK:{GatewayName}] No order number in webhook")]
    private static partial void LogWebhookNoOrder(ILogger logger, string gatewayName);

    [LoggerMessage(Level = LogLevel.Warning, Message = "[WEBHOOK:{GatewayName}] Order not found: {OrderNumber}")]
    private static partial void LogWebhookOrderNotFound(ILogger logger, string gatewayName, string orderNumber);

    [LoggerMessage(Level = LogLevel.Information, Message = "[WEBHOOK:{GatewayName}] Order {OrderNumber} already in terminal state: {Status}")]
    private static partial void LogWebhookAlreadyProcessed(ILogger logger, string gatewayName, string orderNumber, string status);

    [LoggerMessage(Level = LogLevel.Information, Message = "[WEBHOOK:{GatewayName}] Payment completed for order {OrderNumber}")]
    private static partial void LogWebhookCompleted(ILogger logger, string gatewayName, string orderNumber);

    [LoggerMessage(Level = LogLevel.Warning, Message = "[WEBHOOK:{GatewayName}] Payment failed for order {OrderNumber}: {Reason}")]
    private static partial void LogWebhookFailed(ILogger logger, string gatewayName, string orderNumber, string reason);
}

/// <summary>
/// Marker type for webhook endpoint ILogger category.
/// </summary>
internal sealed class WebhookEndpointLogger;
