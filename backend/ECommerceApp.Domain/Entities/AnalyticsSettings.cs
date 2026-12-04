namespace ECommerceApp.Domain.Entities;

/// <summary>
/// Owner-managed analytics configuration (GA4 + Meta Pixel + Meta CAPI + Google Ads).
/// Public identifiers are stored in plaintext; tokens stay encrypted and are never
/// exposed through the public runtime endpoint. One row is authoritative; the
/// newest UpdatedAt wins. Reusing the store for another client/activity means only
/// editing these values from the dashboard — no code changes.
/// </summary>
public class AnalyticsSettings : EntityBase
{
    public bool AnalyticsEnabled { get; set; } = true;

    public string Ga4MeasurementId { get; set; } = string.Empty;

    public string MetaPixelId { get; set; } = string.Empty;

    public bool MetaCapiEnabled { get; set; }

    public string MetaCapiTokenEncrypted { get; set; } = string.Empty;

    public string MetaTestEventCode { get; set; } = string.Empty;

    public string GoogleAdsConversionId { get; set; } = string.Empty;

    public string GoogleAdsDeveloperTokenEncrypted { get; set; } = string.Empty;

    public string? UpdatedBy { get; set; }
}
