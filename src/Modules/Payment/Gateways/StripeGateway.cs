using FAME.Modules.Payment.Domain;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace FAME.Modules.Payment.Gateways;

/// <summary>
/// Stripe configuration.
/// </summary>
public sealed class StripeOptions
{
    public const string SectionName = "Payment:Stripe";

    public string SecretKey { get; set; } = string.Empty;
    public string PublishableKey { get; set; } = string.Empty;
    public string WebhookSecret { get; set; } = string.Empty;
    public string Currency { get; set; } = "usd";
}

/// <summary>
/// Stripe payment gateway implementation using the Stripe API directly via HttpClient.
/// Creates Checkout Sessions for a redirect-based payment flow.
/// </summary>
public sealed partial class StripeGateway : IPaymentGateway, IDisposable
{
    private readonly HttpClient _http;
    private readonly StripeOptions _options;
    private readonly ILogger<StripeGateway> _logger;
    private bool _disposed;

    public PaymentGateway GatewayType => PaymentGateway.Stripe;

    public StripeGateway(IOptions<StripeOptions> options, ILogger<StripeGateway> logger)
    {
        _options = options.Value;
        _logger = logger;

        _http = new HttpClient
        {
            BaseAddress = new Uri("https://api.stripe.com/v1/"),
        };

        var authBytes = Encoding.ASCII.GetBytes($"{_options.SecretKey}:");
        _http.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", Convert.ToBase64String(authBytes));
    }

    public async Task<PaymentInitiationResult> InitiateAsync(PaymentInitiationRequest request, CancellationToken ct = default)
    {
        var formContent = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["payment_method_types[0]"] = "card",
            ["mode"] = "payment",
            ["line_items[0][price_data][currency]"] = _options.Currency,
            ["line_items[0][price_data][unit_amount]"] = ((long)(request.Amount * 100)).ToString(System.Globalization.CultureInfo.InvariantCulture),
            ["line_items[0][price_data][product_data][name]"] = request.Description ?? $"Order {request.OrderNumber}",
            ["customer_email"] = request.CustomerEmail,
            ["success_url"] = request.ReturnUrl ?? "https://firstaidmadeeasy.com/payment/success?session_id={CHECKOUT_SESSION_ID}",
            ["cancel_url"] = request.CancelUrl ?? "https://firstaidmadeeasy.com/payment/cancel",
            ["metadata[order_id]"] = request.OrderId.ToString(),
            ["metadata[order_number]"] = request.OrderNumber,
        });

        using var response = await _http.PostAsync("checkout/sessions", formContent, ct);
        var json = await response.Content.ReadAsStringAsync(ct);

        if (!response.IsSuccessStatusCode)
        {
            LogStripeFailed("InitiateAsync", (int)response.StatusCode, json);
            return PaymentInitiationResult.Failed($"Stripe error: {response.StatusCode}");
        }

        using var doc = JsonDocument.Parse(json);
        var sessionId = doc.RootElement.GetProperty("id").GetString();
        var url = doc.RootElement.GetProperty("url").GetString();

        LogStripeSessionCreated(sessionId ?? "unknown");

        return PaymentInitiationResult.Succeeded(
            gatewayTransactionId: sessionId ?? string.Empty,
            redirectUrl: url);
    }

    public async Task<PaymentVerificationResult> VerifyAsync(string gatewayTransactionId, CancellationToken ct = default)
    {
        using var response = await _http.GetAsync($"checkout/sessions/{gatewayTransactionId}", ct);
        var json = await response.Content.ReadAsStringAsync(ct);

        if (!response.IsSuccessStatusCode)
        {
            return new PaymentVerificationResult
            {
                IsFailed = true,
                GatewayTransactionId = gatewayTransactionId,
                FailureReason = $"Stripe API error: {response.StatusCode}",
            };
        }

        using var doc = JsonDocument.Parse(json);
        var status = doc.RootElement.GetProperty("payment_status").GetString();

        return new PaymentVerificationResult
        {
            IsCompleted = status == "paid",
            IsPending = status is "unpaid" or "no_payment_required",
            IsFailed = status != "paid" && status is not ("unpaid" or "no_payment_required"),
            GatewayTransactionId = gatewayTransactionId,
            GatewayResponse = json,
        };
    }

    public Task<WebhookResult> HandleWebhookAsync(string payload, string? signature, CancellationToken ct = default)
    {
        // Verify Stripe webhook signature
        if (string.IsNullOrEmpty(signature) || string.IsNullOrEmpty(_options.WebhookSecret))
        {
            return Task.FromResult(new WebhookResult { IsValid = false, RawResponse = "Missing signature or secret" });
        }

        if (!VerifyStripeSignature(payload, signature, _options.WebhookSecret))
        {
            LogStripeWebhookInvalid();
            return Task.FromResult(new WebhookResult { IsValid = false, RawResponse = "Invalid signature" });
        }

        using var doc = JsonDocument.Parse(payload);
        var eventType = doc.RootElement.GetProperty("type").GetString();

        if (eventType != "checkout.session.completed")
        {
            return Task.FromResult(new WebhookResult
            {
                IsValid = true,
                RawResponse = payload,
            });
        }

        var session = doc.RootElement.GetProperty("data").GetProperty("object");
        var sessionId = session.GetProperty("id").GetString();

        string? orderNumber = null;
        if (session.TryGetProperty("metadata", out var metadata)
            && metadata.TryGetProperty("order_number", out var orderNum))
        {
            orderNumber = orderNum.GetString();
        }

        var paymentStatus = session.GetProperty("payment_status").GetString();

        LogStripeWebhookProcessed(eventType ?? "unknown", sessionId ?? "unknown");

        return Task.FromResult(new WebhookResult
        {
            IsValid = true,
            OrderNumber = orderNumber,
            GatewayTransactionId = sessionId,
            IsPaymentCompleted = paymentStatus == "paid",
            IsPaymentFailed = paymentStatus != "paid",
            RawResponse = payload,
        });
    }

    public void Dispose()
    {
        if (!_disposed)
        {
            _http.Dispose();
            _disposed = true;
        }
    }

    private static bool VerifyStripeSignature(string payload, string signatureHeader, string secret)
    {
        // Parse t= and v1= from the signature header
        var parts = signatureHeader.Split(',');
        string? timestamp = null;
        string? v1Signature = null;

        foreach (var part in parts)
        {
            var trimmed = part.Trim();
            if (trimmed.StartsWith("t=", StringComparison.Ordinal))
                timestamp = trimmed[2..];
            else if (trimmed.StartsWith("v1=", StringComparison.Ordinal))
                v1Signature = trimmed[3..];
        }

        if (timestamp is null || v1Signature is null)
            return false;

        var signedPayload = $"{timestamp}.{payload}";
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret));
        var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(signedPayload));
        var expectedSignature = Convert.ToHexStringLower(hash);

        return CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(expectedSignature),
            Encoding.UTF8.GetBytes(v1Signature));
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "[STRIPE] Checkout session created: {SessionId}")]
    private partial void LogStripeSessionCreated(string sessionId);

    [LoggerMessage(Level = LogLevel.Error, Message = "[STRIPE] API call '{Operation}' failed — status={StatusCode}, body={Body}")]
    private partial void LogStripeFailed(string operation, int statusCode, string body);

    [LoggerMessage(Level = LogLevel.Warning, Message = "[STRIPE] Webhook signature validation failed")]
    private partial void LogStripeWebhookInvalid();

    [LoggerMessage(Level = LogLevel.Information, Message = "[STRIPE] Webhook processed: {EventType} for session {SessionId}")]
    private partial void LogStripeWebhookProcessed(string eventType, string sessionId);
}
