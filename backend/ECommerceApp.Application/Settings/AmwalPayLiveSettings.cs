using System.Text.Json.Serialization;

namespace ECommerceApp.Application.Settings;

/// <summary>Environment endpoints used when an owner has not overridden a URL.</summary>
public static class AmwalPayEndpoints
{
    public const string TestBaseUrl = "https://test.amwalpg.com:14443";
    public const string ProductionBaseUrl = "https://webhook.amwalpg.com";
    public const string TestCheckoutScriptUrl = "https://test.amwalpg.com:7443/js/SmartBox.js?v=1.1";
    public const string ProductionCheckoutScriptUrl = "https://checkout.amwalpg.com/js/SmartBox.js?v=1.1";
}

/// <summary>
/// Immutable resolved snapshot used for a single AmwalPay operation.
/// <see cref="SecureHashKey"/> is plaintext in memory only. Never serialize or log
/// this object; use the masked DTO for API responses.
/// </summary>
public sealed class AmwalPayLiveSettings
{
    public bool UseTestEnvironment { get; init; }
    public string MerchantId { get; init; } = string.Empty;
    public string TerminalId { get; init; } = string.Empty;

    [JsonIgnore]
    public string SecureHashKey { get; init; } = string.Empty;

    public string BaseUrl { get; init; } = string.Empty;
    public string WebhookBaseUrl { get; init; } = string.Empty;
    public string CheckoutScriptUrl { get; init; } = string.Empty;
    public string InitializePaymentPath { get; init; } = "/MerchantOrder/InitializePayment";
    public string VerificationPath { get; init; } = "/Transaction/GetByMerchantReference";
    public int CurrencyId { get; init; } = 512;
    public int LanguageId { get; init; }
    public int PaymentViewType { get; init; } = 2;
    public string PrimaryColor { get; init; } = "#7F22FF";
    public string ReturnUrl { get; init; } = string.Empty;
    public string CancelUrl { get; init; } = string.Empty;
    public string CallbackUrl { get; init; } = string.Empty;
    public string CloudNotificationUrl { get; init; } = string.Empty;

    /// <summary>Language value used in the payment request hash.</summary>
    public int EffectiveLanguage => LanguageId;

    public string EffectiveBaseUrl =>
        string.IsNullOrWhiteSpace(BaseUrl) ? WebhookBaseUrl.TrimEnd('/') : BaseUrl.TrimEnd('/');
}
