namespace ECommerceApp.Domain.Entities;

/// <summary>
/// Owner-managed AmwalPay configuration. Only the encrypted form of the secure hash
/// key is persisted; the plaintext secret is never written to the database or logs.
/// </summary>
public class StorePaymentSettings : EntityBase
{
    public bool UseTestEnvironment { get; set; } = true;

    public string MerchantId { get; set; } = string.Empty;

    public string TerminalId { get; set; } = string.Empty;

    public string SecureHashKeyEncrypted { get; set; } = string.Empty;

    public string BaseUrl { get; set; } = string.Empty;

    public string CheckoutScriptUrl { get; set; } = string.Empty;

    public int CurrencyId { get; set; } = 512;

    public int LanguageId { get; set; }

    public int PaymentViewType { get; set; } = 2;

    public string PrimaryColor { get; set; } = "#7F22FF";

    public string ReturnUrl { get; set; } = string.Empty;

    public string CancelUrl { get; set; } = string.Empty;

    public string NotificationEmail { get; set; } = "carthage.consult9@gmail.com";

    public bool OrderNotificationsEnabled { get; set; } = true;

    public bool PaymentNotificationsEnabled { get; set; } = true;

    public bool LowStockNotificationsEnabled { get; set; } = true;

    public string? UpdatedBy { get; set; }
}
