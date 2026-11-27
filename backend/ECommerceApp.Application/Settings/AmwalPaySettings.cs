namespace ECommerceApp.Application.Settings;

public class AmwalPaySettings
{
    public string MerchantId { get; set; } = string.Empty;
    public string TerminalId { get; set; } = string.Empty;
    public string SecureHashKey { get; set; } = string.Empty;

    /// <summary>Webhook API base URL. WebhookBaseUrl is accepted as a local-env alias.</summary>
    public string BaseUrl { get; set; } = string.Empty;
    public string WebhookBaseUrl { get; set; } = string.Empty;
    public string CheckoutScriptUrl { get; set; } = string.Empty;

    public string InitializePaymentPath { get; set; } = "/MerchantOrder/InitializePayment";
    public string VerificationPath { get; set; } = "/Transaction/GetByMerchantReference";

    public int CurrencyId { get; set; } = 512;
    public int Language { get; set; } = 0;
    public int LanguageId { get; set; } = 0;
    public int PaymentViewType { get; set; } = 2;
    public string PrimaryColor { get; set; } = "#7F22FF";
    public bool UseTestEnvironment { get; set; } = true;

    public string ReturnUrl { get; set; } = string.Empty;
    public string CancelUrl { get; set; } = string.Empty;
    public string CallbackUrl { get; set; } = string.Empty;
    public string CloudNotificationUrl { get; set; } = string.Empty;

    public string EffectiveBaseUrl => string.IsNullOrWhiteSpace(BaseUrl) ? WebhookBaseUrl.TrimEnd('/') : BaseUrl.TrimEnd('/');
    public int EffectiveLanguage => LanguageId != 0 ? LanguageId : Language;
}
