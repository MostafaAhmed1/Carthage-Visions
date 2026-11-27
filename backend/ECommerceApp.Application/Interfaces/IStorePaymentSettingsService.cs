using ECommerceApp.Application.Dtos.StorePaymentSettings;
using ECommerceApp.Application.Settings;

namespace ECommerceApp.Application.Interfaces;

/// <summary>
/// Owner-controlled AmwalPay settings. The persisted row is authoritative once it
/// exists; configuration values are used only as initial defaults.
/// </summary>
public interface IStorePaymentSettingsService
{
    /// <summary>Loads the persisted row (or configuration defaults) into the live cache.</summary>
    Task InitializeAsync(CancellationToken cancellationToken = default);

    /// <summary>Returns the owner view with the secret masked.</summary>
    Task<StorePaymentSettingsDto> GetAsync(CancellationToken cancellationToken = default);

    /// <summary>Upserts the owner settings and refreshes the live cache.</summary>
    Task<StorePaymentSettingsDto> SaveAsync(
        UpdateStorePaymentSettingsDto request,
        string? updatedBy = null,
        CancellationToken cancellationToken = default);

    /// <summary>Returns the already loaded snapshot without any I/O.</summary>
    AmwalPayLiveSettings ResolveLiveSettings();

    /// <summary>Returns the live snapshot, initializing it on first use.</summary>
    Task<AmwalPayLiveSettings> GetLiveSettingsAsync(CancellationToken cancellationToken = default);
}
