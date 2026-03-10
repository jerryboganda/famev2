using FAME.Modules.Payment.Domain;

namespace FAME.Modules.Payment.Gateways;

/// <summary>
/// Abstraction for a payment gateway. Each implementation handles
/// a specific provider (Stripe, JazzCash, Easypaisa).
/// </summary>
public interface IPaymentGateway
{
    /// <summary>Which gateway this implementation handles.</summary>
    PaymentGateway GatewayType { get; }

    /// <summary>
    /// Initiate a payment. Returns a redirect URL or client token
    /// that the frontend uses to complete the payment flow.
    /// </summary>
    Task<PaymentInitiationResult> InitiateAsync(PaymentInitiationRequest request, CancellationToken ct = default);

    /// <summary>
    /// Verify a payment by its gateway-specific transaction ID.
    /// Used for status polling and reconciliation.
    /// </summary>
    Task<PaymentVerificationResult> VerifyAsync(string gatewayTransactionId, CancellationToken ct = default);

    /// <summary>
    /// Handle an incoming webhook/callback from the gateway.
    /// Validates the signature and returns the payment outcome.
    /// </summary>
    Task<WebhookResult> HandleWebhookAsync(string payload, string? signature, CancellationToken ct = default);
}

// ── Request / Result Models ─────────────────────────────────

public sealed record PaymentInitiationRequest
{
    public required Guid OrderId { get; init; }
    public required string OrderNumber { get; init; }
    public required decimal Amount { get; init; }
    public required string Currency { get; init; }
    public required string CustomerEmail { get; init; }
    public required string CustomerName { get; init; }
    public string? Description { get; init; }
    public string? ReturnUrl { get; init; }
    public string? CancelUrl { get; init; }
    public string? WebhookUrl { get; init; }
    public Dictionary<string, string> Metadata { get; init; } = [];
}

public sealed record PaymentInitiationResult
{
    public bool Success { get; init; }
    public string? GatewayTransactionId { get; init; }
    public string? RedirectUrl { get; init; }
    public string? ClientSecret { get; init; }
    public string? ErrorMessage { get; init; }
    public Dictionary<string, string> FormData { get; init; } = [];

    public static PaymentInitiationResult Succeeded(
        string gatewayTransactionId,
        string? redirectUrl = null,
        string? clientSecret = null,
        Dictionary<string, string>? formData = null) => new()
    {
        Success = true,
        GatewayTransactionId = gatewayTransactionId,
        RedirectUrl = redirectUrl,
        ClientSecret = clientSecret,
        FormData = formData ?? [],
    };

    public static PaymentInitiationResult Failed(string error) => new()
    {
        Success = false,
        ErrorMessage = error,
    };
}

public sealed record PaymentVerificationResult
{
    public bool IsCompleted { get; init; }
    public bool IsFailed { get; init; }
    public bool IsPending { get; init; }
    public string? GatewayTransactionId { get; init; }
    public string? GatewayResponse { get; init; }
    public string? FailureReason { get; init; }
    public decimal? Amount { get; init; }
}

public sealed record WebhookResult
{
    public bool IsValid { get; init; }
    public string? OrderNumber { get; init; }
    public string? GatewayTransactionId { get; init; }
    public bool IsPaymentCompleted { get; init; }
    public bool IsPaymentFailed { get; init; }
    public string? FailureReason { get; init; }
    public string? RawResponse { get; init; }
}

/// <summary>
/// Resolves the correct IPaymentGateway implementation for a given gateway type.
/// </summary>
public interface IPaymentGatewayFactory
{
    IPaymentGateway GetGateway(PaymentGateway gatewayType);
}
