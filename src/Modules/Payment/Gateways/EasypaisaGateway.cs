using FAME.Modules.Payment.Domain;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace FAME.Modules.Payment.Gateways;

/// <summary>
/// Easypaisa configuration for Pakistan mobile payments.
/// Uses a hosted checkout redirect / REST API flow.
/// </summary>
public sealed class EasypaisaOptions
{
    public const string SectionName = "Payment:Easypaisa";

    public string StoreId { get; set; } = string.Empty;
    public string HashKey { get; set; } = string.Empty;
    public string AccountNum { get; set; } = string.Empty;
    public string ReturnUrl { get; set; } = string.Empty;
    public string BaseUrl { get; set; } = "https://easypay.easypaisa.com.pk/easypay/Index.jsf";
    public bool IsSandbox { get; set; } = true;
}

/// <summary>
/// Easypaisa payment gateway for Pakistan.
/// Uses hosted checkout page: generates form data for redirect + HMAC verification.
/// </summary>
public sealed partial class EasypaisaGateway : IPaymentGateway
{
    private readonly EasypaisaOptions _options;
    private readonly ILogger<EasypaisaGateway> _logger;

    public PaymentGateway GatewayType => PaymentGateway.Easypaisa;

    public EasypaisaGateway(IOptions<EasypaisaOptions> options, ILogger<EasypaisaGateway> logger)
    {
        _options = options.Value;
        _logger = logger;
    }

    public Task<PaymentInitiationResult> InitiateAsync(PaymentInitiationRequest request, CancellationToken ct = default)
    {
        var orderId = request.OrderNumber;
        var amount = request.Amount.ToString("F2", System.Globalization.CultureInfo.InvariantCulture);
        var now = DateTimeOffset.UtcNow.ToOffset(TimeSpan.FromHours(5)); // PKT
        var expiryDate = now.AddHours(24).ToString("yyyyMMddHHmmss", System.Globalization.CultureInfo.InvariantCulture);
        var postBackUrl = request.ReturnUrl ?? _options.ReturnUrl;

        // Build hash string: storeId + amount + orderId + postBackUrl + expiryDate
        var hashInput = $"{_options.StoreId}{amount}{orderId}{postBackUrl}{expiryDate}";
        var hash = ComputeHmacSha256(hashInput, _options.HashKey);

        var formData = new Dictionary<string, string>
        {
            ["storeId"] = _options.StoreId,
            ["amount"] = amount,
            ["orderId"] = orderId,
            ["postBackURL"] = postBackUrl,
            ["expiryDate"] = expiryDate,
            ["merchantHashedReq"] = hash,
            ["autoRedirect"] = "1",
            ["paymentMethod"] = "InitialReq",
            ["emailAddr"] = request.CustomerEmail ?? string.Empty,
            ["_postUrl"] = _options.BaseUrl,
        };

        LogEasypaisaInitiated(orderId, amount);

        return Task.FromResult(PaymentInitiationResult.Succeeded(
            gatewayTransactionId: orderId,
            redirectUrl: _options.BaseUrl,
            formData: formData));
    }

    public Task<PaymentVerificationResult> VerifyAsync(string gatewayTransactionId, CancellationToken ct = default)
    {
        // Easypaisa verification relies on the callback / IPN
        return Task.FromResult(new PaymentVerificationResult
        {
            IsPending = true,
            GatewayTransactionId = gatewayTransactionId,
            GatewayResponse = "Easypaisa payments are verified via callback",
        });
    }

    public Task<WebhookResult> HandleWebhookAsync(string payload, string? signature, CancellationToken ct = default)
    {
        // Easypaisa sends form-encoded response to the postBackUrl
        var parsed = ParseFormData(payload);

        if (!parsed.TryGetValue("status", out var statusValue))
        {
            // Try JSON format as fallback
            try
            {
                using var doc = JsonDocument.Parse(payload);
                statusValue = doc.RootElement.TryGetProperty("status", out var s) ? s.GetString() : null;
                if (doc.RootElement.TryGetProperty("orderId", out var oid))
                {
                    parsed["orderId"] = oid.GetString() ?? string.Empty;
                }
                if (doc.RootElement.TryGetProperty("transactionId", out var tid))
                {
                    parsed["transactionId"] = tid.GetString() ?? string.Empty;
                }
            }
            catch (JsonException)
            {
                return Task.FromResult(new WebhookResult
                {
                    IsValid = false,
                    RawResponse = payload,
                });
            }
        }

        parsed.TryGetValue("orderId", out var orderId);
        parsed.TryGetValue("transactionId", out var transactionId);

        var isSuccess = string.Equals(statusValue, "0000", StringComparison.Ordinal)
            || string.Equals(statusValue, "SUCCESS", StringComparison.OrdinalIgnoreCase);

        LogEasypaisaWebhookProcessed(orderId ?? "unknown", statusValue ?? "null");

        return Task.FromResult(new WebhookResult
        {
            IsValid = true,
            OrderNumber = orderId,
            GatewayTransactionId = transactionId ?? orderId,
            IsPaymentCompleted = isSuccess,
            IsPaymentFailed = !isSuccess,
            FailureReason = isSuccess ? null : $"Easypaisa status: {statusValue}",
            RawResponse = payload,
        });
    }

    private static string ComputeHmacSha256(string data, string key)
    {
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(key));
        var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(data));
        return Convert.ToBase64String(hash);
    }

    private static Dictionary<string, string> ParseFormData(string formEncoded)
    {
        var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var pair in formEncoded.Split('&'))
        {
            var parts = pair.Split('=', 2);
            if (parts.Length == 2)
            {
                result[Uri.UnescapeDataString(parts[0])] = Uri.UnescapeDataString(parts[1]);
            }
        }
        return result;
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "[EASYPAISA] Payment initiated: order={OrderId} amount={Amount}")]
    private partial void LogEasypaisaInitiated(string orderId, string amount);

    [LoggerMessage(Level = LogLevel.Information, Message = "[EASYPAISA] Webhook: order={OrderId} status={Status}")]
    private partial void LogEasypaisaWebhookProcessed(string orderId, string status);
}
