namespace ECommerceApp.Domain.Entities;

/// <summary>
/// Owner-managed contact channels (WhatsApp, call, email, social pages).
/// Empty values mean "hidden": the storefront never renders a link for an
/// empty field. Until the owner saves, the shop.js fallback values apply.
/// Reusing the store for another client/activity means only editing these
/// values from the dashboard — no code changes.
/// </summary>
public class ContactSettings : EntityBase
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

    public string? UpdatedBy { get; set; }
}
