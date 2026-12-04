namespace ECommerceApp.Application.Dtos.Contact;

/// <summary>
/// Owner-facing contact channels. No secrets here — everything is public by
/// nature. Empty strings are valid and mean "do not render this link".
/// </summary>
public class ContactSettingsDto
{
    public Guid Id { get; set; }
    public string WhatsappDigits { get; set; } = string.Empty;
    public string WhatsappDisplay { get; set; } = string.Empty;
    public string PhoneE164 { get; set; } = string.Empty;
    public string PhoneDisplay { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string InstagramUrl { get; set; } = string.Empty;
    public string FacebookUrl { get; set; } = string.Empty;
    public string TiktokUrl { get; set; } = string.Empty;
    public string XUrl { get; set; } = string.Empty;
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }
}

public class UpdateContactSettingsDto
{
    public string WhatsappDigits { get; set; } = string.Empty;
    public string WhatsappDisplay { get; set; } = string.Empty;
    public string PhoneE164 { get; set; } = string.Empty;
    public string PhoneDisplay { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string InstagramUrl { get; set; } = string.Empty;
    public string FacebookUrl { get; set; } = string.Empty;
    public string TiktokUrl { get; set; } = string.Empty;
    public string XUrl { get; set; } = string.Empty;
}

/// <summary>
/// Public runtime view. The storefront merges this over the shop.js fallback;
/// empty fields hide their links everywhere.
/// </summary>
public class ContactPublicDto
{
    /// <summary>False before the first owner save; the storefront then uses shop.js fallback.</summary>
    public bool HasRow { get; set; }
    public string WhatsappDigits { get; set; } = string.Empty;
    public string WhatsappDisplay { get; set; } = string.Empty;
    public string PhoneE164 { get; set; } = string.Empty;
    public string PhoneDisplay { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string InstagramUrl { get; set; } = string.Empty;
    public string FacebookUrl { get; set; } = string.Empty;
    public string TiktokUrl { get; set; } = string.Empty;
    public string XUrl { get; set; } = string.Empty;
}
