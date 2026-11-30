namespace ECommerceApp.Application.Dtos.StorePaymentSettings;

/// <summary>
/// Owner-facing view. The secure hash key is represented by a mask only; the
/// plaintext secret is never returned by the API.
/// </summary>
public class StorePaymentSettingsDto
{
    public Guid Id { get; set; }
    public bool UseTestEnvironment { get; set; }
    public string MerchantId { get; set; } = string.Empty;
    public string TerminalId { get; set; } = string.Empty;
    public string SecureHashKeyMasked { get; set; } = string.Empty;
    public bool SecureHashKeyConfigured { get; set; }
    public string BaseUrl { get; set; } = string.Empty;
    public string CheckoutScriptUrl { get; set; } = string.Empty;
    public int CurrencyId { get; set; }
    public int LanguageId { get; set; }
    public int PaymentViewType { get; set; }
    public string PrimaryColor { get; set; } = string.Empty;
    public string ReturnUrl { get; set; } = string.Empty;
    public string CancelUrl { get; set; } = string.Empty;
    public string NotificationEmail { get; set; } = "carthage.consult9@gmail.com";
    public bool OrderNotificationsEnabled { get; set; } = true;
    public bool PaymentNotificationsEnabled { get; set; } = true;
    public bool LowStockNotificationsEnabled { get; set; } = true;
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }
}

/// <summary>
/// Owner PUT payload. An empty <see cref="SecureHashKey"/> keeps the existing
/// encrypted secret unchanged.
/// </summary>
public class UpdateStorePaymentSettingsDto
{
    public bool UseTestEnvironment { get; set; }
    public string MerchantId { get; set; } = string.Empty;
    public string TerminalId { get; set; } = string.Empty;
    public string? SecureHashKey { get; set; }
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
}
