using FAME.Modules.Payment.Domain;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace FAME.Modules.Payment.Gateways;

/// <summary>
/// Resolves the correct payment gateway implementation based on the gateway type.
/// Falls back to ManualGateway for unsupported types.
/// </summary>
public sealed partial class PaymentGatewayFactory : IPaymentGatewayFactory
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<PaymentGatewayFactory> _logger;

    public PaymentGatewayFactory(IServiceProvider serviceProvider, ILogger<PaymentGatewayFactory> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    public IPaymentGateway GetGateway(PaymentGateway gatewayType)
    {
        var gateways = _serviceProvider.GetServices<IPaymentGateway>();
        var gateway = gateways.FirstOrDefault(g => g.GatewayType == gatewayType);

        if (gateway is not null)
        {
            LogGatewayResolved(gatewayType.ToString());
            return gateway;
        }

        LogGatewayFallback(gatewayType.ToString());
        return gateways.First(g => g.GatewayType == PaymentGateway.Manual);
    }

    [LoggerMessage(Level = LogLevel.Debug, Message = "[PAYMENT] Resolved gateway: {GatewayType}")]
    private partial void LogGatewayResolved(string gatewayType);

    [LoggerMessage(Level = LogLevel.Warning, Message = "[PAYMENT] No gateway found for {GatewayType}, falling back to Manual")]
    private partial void LogGatewayFallback(string gatewayType);
}

/// <summary>
/// Manual payment gateway — for bank transfers and manual confirmation.
/// No external API calls; order stays in Pending until admin confirms.
/// </summary>
public sealed class ManualGateway : IPaymentGateway
{
    public PaymentGateway GatewayType => PaymentGateway.Manual;

    public Task<PaymentInitiationResult> InitiateAsync(PaymentInitiationRequest request, CancellationToken ct = default)
    {
        // Manual payments don't redirect — they just create a pending order
        return Task.FromResult(PaymentInitiationResult.Succeeded(
            gatewayTransactionId: $"MANUAL-{request.OrderNumber}"));
    }

    public Task<PaymentVerificationResult> VerifyAsync(string gatewayTransactionId, CancellationToken ct = default)
    {
        // Manual payments can't be verified automatically
        return Task.FromResult(new PaymentVerificationResult
        {
            IsPending = true,
            GatewayTransactionId = gatewayTransactionId,
            GatewayResponse = "Manual payment — awaiting admin confirmation",
        });
    }

    public Task<WebhookResult> HandleWebhookAsync(string payload, string? signature, CancellationToken ct = default)
    {
        return Task.FromResult(new WebhookResult
        {
            IsValid = false,
            RawResponse = "Manual gateway does not support webhooks",
        });
    }
}
