using ECommerceApp.Application.Dtos.Analytics;
using ECommerceApp.Application.Settings;

namespace ECommerceApp.Application.Interfaces;

/// <summary>
/// Owner-controlled analytics settings. The persisted row is authoritative once it
/// exists; empty values fall back to configuration-free defaults (feature off).
/// Secrets live only in memory on the server for CAPI and are never serialized
/// to the public endpoint.
/// </summary>
public interface IAnalyticsSettingsService
{
    /// <summary>Loads the persisted row into the live cache.</summary>
    Task InitializeAsync(CancellationToken cancellationToken = default);

    /// <summary>Returns the owner view with secrets masked.</summary>
    Task<AnalyticsSettingsDto> GetAsync(CancellationToken cancellationToken = default);

    /// <summary>Returns the public runtime view (identifiers only).</summary>
    Task<AnalyticsPublicDto> GetPublicAsync(CancellationToken cancellationToken = default);

    /// <summary>Upserts the owner settings and refreshes the live cache.</summary>
    Task<AnalyticsSettingsDto> SaveAsync(
        UpdateAnalyticsSettingsDto request,
        string? updatedBy = null,
        CancellationToken cancellationToken = default);

    /// <summary>Returns the already loaded snapshot without any I/O.</summary>
    AnalyticsLiveSettings ResolveLiveSettings();

    /// <summary>Returns the live snapshot, initializing it on first use.</summary>
    Task<AnalyticsLiveSettings> GetLiveSettingsAsync(CancellationToken cancellationToken = default);
}
