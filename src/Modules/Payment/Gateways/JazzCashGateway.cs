using FAME.Modules.Payment.Domain;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Security.Cryptography;
using System.Text;

namespace FAME.Modules.Payment.Gateways;

/// <summary>
/// JazzCash configuration for Pakistan mobile payments.
/// JazzCash uses a server-to-server MIGS-based redirect flow.
/// </summary>
public sealed class JazzCashOptions
{
    public const string SectionName = "Payment:JazzCash";

    public string MerchantId { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string IntegritySalt { get; set; } = string.Empty;
    public string ReturnUrl { get; set; } = string.Empty;
    public string BaseUrl { get; set; } = "https://sandbox.jazzcash.com.pk/CustomerPortal/transactionmanagement/merchantform/";
    public bool IsSandbox { get; set; } = true;
}

/// <summary>
/// JazzCash payment gateway for Pakistan.
/// Uses MIGS redirect flow: generates form data that the frontend POSTs to JazzCash.
/// </summary>
public sealed partial class JazzCashGateway : IPaymentGateway
{
    private readonly JazzCashOptions _options;
    private readonly ILogger<JazzCashGateway> _logger;

    public PaymentGateway GatewayType => PaymentGateway.JazzCash;

    public JazzCashGateway(IOptions<JazzCashOptions> options, ILogger<JazzCashGateway> logger)
    {
        _options = options.Value;
        _logger = logger;
    }

    public Task<PaymentInitiationResult> InitiateAsync(PaymentInitiationRequest request, CancellationToken ct = default)
    {
        var now = DateTimeOffset.UtcNow.ToOffset(TimeSpan.FromHours(5)); // PKT
        var txnRefNo = $"T{now:yyyyMMddHHmmss}{Random.Shared.Next(1000, 9999)}";
        var amountCents = ((long)(request.Amount * 100)).ToString(System.Globalization.CultureInfo.InvariantCulture);
        var expiryDate = now.AddHours(24).ToString("yyyyMMddHHmmss", System.Globalization.CultureInfo.InvariantCulture);

        var formData = new SortedDictionary<string, string>(StringComparer.Ordinal)
        {
            ["pp_Version"] = "1.1",
            ["pp_TxnType"] = "MWALLET",
            ["pp_Language"] = "EN",
            ["pp_MerchantID"] = _options.MerchantId,
            ["pp_Password"] = _options.Password,
            ["pp_TxnRefNo"] = txnRefNo,
            ["pp_Amount"] = amountCents,
            ["pp_TxnCurrency"] = "PKR",
            ["pp_TxnDateTime"] = now.ToString("yyyyMMddHHmmss", System.Globalization.CultureInfo.InvariantCulture),
            ["pp_BillReference"] = request.OrderNumber,
            ["pp_Description"] = request.Description ?? $"FAME Order {request.OrderNumber}",
            ["pp_TxnExpiryDateTime"] = expiryDate,
            ["pp_ReturnURL"] = request.ReturnUrl ?? _options.ReturnUrl,
            ["ppmpf_1"] = request.OrderId.ToString(),
        };

        // Compute HMAC-SHA256 hash for integrity
        var hash = ComputeHash(formData, _options.IntegritySalt);
        formData["pp_SecureHash"] = hash;

        var result = new Dictionary<string, string>(formData);
        result["_postUrl"] = _options.BaseUrl;

        LogJazzCashInitiated(txnRefNo, request.OrderNumber);

        return Task.FromResult(PaymentInitiationResult.Succeeded(
            gatewayTransactionId: txnRefNo,
            redirectUrl: _options.BaseUrl,
            formData: result));
    }

    public Task<PaymentVerificationResult> VerifyAsync(string gatewayTransactionId, CancellationToken ct = default)
    {
        // JazzCash does not provide a query API in the sandbox —
        // verification is done via the return URL callback or webhook
        return Task.FromResult(new PaymentVerificationResult
        {
            IsPending = true,
            GatewayTransactionId = gatewayTransactionId,
            GatewayResponse = "JazzCash payments are verified via callback",
        });
    }

    public Task<WebhookResult> HandleWebhookAsync(string payload, string? signature, CancellationToken ct = default)
    {
        // JazzCash sends form-encoded data to the return URL
        var parsed = ParseFormData(payload);

        if (!parsed.TryGetValue("pp_ResponseCode", out var responseCode))
        {
            return Task.FromResult(new WebhookResult
            {
                IsValid = false,
                RawResponse = payload,
            });
        }

        // Verify the hash
        if (parsed.TryGetValue("pp_SecureHash", out var receivedHash))
        {
            var dataForHash = new SortedDictionary<string, string>(StringComparer.Ordinal);
            foreach (var (key, value) in parsed)
            {
                if (key != "pp_SecureHash" && !string.IsNullOrEmpty(value))
                {
                    dataForHash[key] = value;
                }
            }
            var expectedHash = ComputeHash(dataForHash, _options.IntegritySalt);

            if (!string.Equals(receivedHash, expectedHash, StringComparison.OrdinalIgnoreCase))
            {
                LogJazzCashHashMismatch();
                return Task.FromResult(new WebhookResult { IsValid = false, RawResponse = "Hash mismatch" });
            }
        }

        parsed.TryGetValue("pp_TxnRefNo", out var txnRefNo);
        parsed.TryGetValue("pp_BillReference", out var billRef);

        var isSuccess = responseCode == "000";

        LogJazzCashWebhookProcessed(txnRefNo ?? "unknown", responseCode);

        return Task.FromResult(new WebhookResult
        {
            IsValid = true,
            OrderNumber = billRef,
            GatewayTransactionId = txnRefNo,
            IsPaymentCompleted = isSuccess,
            IsPaymentFailed = !isSuccess,
            FailureReason = isSuccess ? null : $"JazzCash response code: {responseCode}",
            RawResponse = payload,
        });
    }

    private static string ComputeHash(SortedDictionary<string, string> data, string salt)
    {
        var sb = new StringBuilder(salt);
        foreach (var (_, value) in data)
        {
            if (!string.IsNullOrEmpty(value))
            {
                sb.Append('&').Append(value);
            }
        }

        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(salt));
        var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(sb.ToString()));
        return Convert.ToHexStringLower(hash);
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

    [LoggerMessage(Level = LogLevel.Information, Message = "[JAZZCASH] Payment initiated: txn={TxnRefNo} order={OrderNumber}")]
    private partial void LogJazzCashInitiated(string txnRefNo, string orderNumber);

    [LoggerMessage(Level = LogLevel.Warning, Message = "[JAZZCASH] Webhook hash mismatch")]
    private partial void LogJazzCashHashMismatch();

    [LoggerMessage(Level = LogLevel.Information, Message = "[JAZZCASH] Webhook: txn={TxnRefNo} code={ResponseCode}")]
    private partial void LogJazzCashWebhookProcessed(string txnRefNo, string responseCode);
}
