namespace ECommerceApp.Application.Dtos.Analytics;

/// <summary>
/// Owner-facing view. Tokens are represented by masks only; plaintext secrets are
/// never returned by any API, including the admin one.
/// </summary>
public class AnalyticsSettingsDto
{
    public Guid Id { get; set; }
    public bool AnalyticsEnabled { get; set; } = true;
    public string Ga4MeasurementId { get; set; } = string.Empty;
    public string MetaPixelId { get; set; } = string.Empty;
    public bool MetaCapiEnabled { get; set; }
    public string MetaCapiTokenMasked { get; set; } = string.Empty;
    public bool MetaCapiTokenConfigured { get; set; }
    public string MetaTestEventCode { get; set; } = string.Empty;
    public string GoogleAdsConversionId { get; set; } = string.Empty;
    public string GoogleAdsDeveloperTokenMasked { get; set; } = string.Empty;
    public bool GoogleAdsDeveloperTokenConfigured { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }
}

/// <summary>
/// Owner PUT payload. An empty token keeps the existing encrypted secret unchanged.
/// </summary>
public class UpdateAnalyticsSettingsDto
{
    public bool AnalyticsEnabled { get; set; } = true;
    public string Ga4MeasurementId { get; set; } = string.Empty;
    public string MetaPixelId { get; set; } = string.Empty;
    public bool MetaCapiEnabled { get; set; }
    public string? MetaCapiToken { get; set; }
    public string MetaTestEventCode { get; set; } = string.Empty;
    public string GoogleAdsConversionId { get; set; } = string.Empty;
    public string? GoogleAdsDeveloperToken { get; set; }
}

/// <summary>
/// Public runtime view. Contains identifiers only — never secrets. The storefront
/// fetches this after cookie consent and merges it over the shop.js fallback.
/// </summary>
public class AnalyticsPublicDto
{
    public bool AnalyticsEnabled { get; set; }
    public string Ga4MeasurementId { get; set; } = string.Empty;
    public string MetaPixelId { get; set; } = string.Empty;
    public string GoogleAdsConversionId { get; set; } = string.Empty;
}
