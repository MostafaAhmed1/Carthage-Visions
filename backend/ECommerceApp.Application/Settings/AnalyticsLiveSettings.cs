namespace ECommerceApp.Application.Settings;

/// <summary>
/// In-memory snapshot of the analytics configuration. Secrets are kept here for
/// server-side Conversions API calls only and are never sent to any client.
/// </summary>
public sealed class AnalyticsLiveSettings
{
    public bool AnalyticsEnabled { get; init; } = true;

    public string Ga4MeasurementId { get; init; } = string.Empty;

    public string MetaPixelId { get; init; } = string.Empty;

    public bool MetaCapiEnabled { get; init; }

    public string MetaCapiToken { get; init; } = string.Empty;

    public string MetaTestEventCode { get; init; } = string.Empty;

    public string GoogleAdsConversionId { get; init; } = string.Empty;

    public string GoogleAdsDeveloperToken { get; init; } = string.Empty;
}
