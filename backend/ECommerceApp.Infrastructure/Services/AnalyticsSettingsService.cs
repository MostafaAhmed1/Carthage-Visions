using System.Text.RegularExpressions;
using ECommerceApp.Application.Dtos.Analytics;
using ECommerceApp.Application.Interfaces;
using ECommerceApp.Application.Settings;
using ECommerceApp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using AnalyticsEntity = ECommerceApp.Domain.Entities.AnalyticsSettings;

namespace ECommerceApp.Infrastructure.Services;

/// <summary>
/// Loads owner analytics settings once and keeps an immutable in-memory snapshot.
/// Reads for the admin UI go to the database so the owner always sees the
/// authoritative persisted values. Secrets are decrypted only on the server and
/// are never included in the public runtime DTO.
/// </summary>
public sealed class AnalyticsSettingsService : IAnalyticsSettingsService
{
    private const string SecretMask = "********";

    private static readonly Regex Ga4Pattern = new(@"^G-[A-Z0-9]{6,20}$", RegexOptions.Compiled);
    private static readonly Regex PixelPattern = new(@"^\d{8,20}$", RegexOptions.Compiled);

    private readonly PaymentSettingsEncryption _encryption;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<AnalyticsSettingsService> _logger;
    private readonly SemaphoreSlim _gate = new(1, 1);
    private AnalyticsLiveSettings? _liveSettings;

    public AnalyticsSettingsService(
        IOptions<AuthSettings> authOptions,
        IServiceScopeFactory scopeFactory,
        ILogger<AnalyticsSettingsService> logger)
    {
        _encryption = new PaymentSettingsEncryption(authOptions);
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        if (Volatile.Read(ref _liveSettings) != null)
            return;

        await _gate.WaitAsync(cancellationToken);
        try
        {
            if (Volatile.Read(ref _liveSettings) != null)
                return;

            AnalyticsEntity? row = null;
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                row = await db.AnalyticsSettings
                    .AsNoTracking()
                    .OrderByDescending(s => s.UpdatedAt)
                    .FirstOrDefaultAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Could not load persisted analytics settings; analytics stays disabled until saved.");
            }

            Publish(BuildLiveSettings(row));
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task<AnalyticsSettingsDto> GetAsync(CancellationToken cancellationToken = default)
    {
        AnalyticsEntity? row = null;
        try
        {
            using var scope = _scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            row = await db.AnalyticsSettings
                .AsNoTracking()
                .OrderByDescending(s => s.UpdatedAt)
                .FirstOrDefaultAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Could not read persisted analytics settings; returning defaults.");
        }

        return MapToDto(row);
    }

    public async Task<AnalyticsPublicDto> GetPublicAsync(CancellationToken cancellationToken = default)
    {
        var live = await GetLiveSettingsAsync(cancellationToken);
        return new AnalyticsPublicDto
        {
            AnalyticsEnabled = live.AnalyticsEnabled,
            Ga4MeasurementId = live.Ga4MeasurementId,
            MetaPixelId = live.MetaPixelId,
            GoogleAdsConversionId = live.GoogleAdsConversionId,
        };
    }

    public async Task<AnalyticsSettingsDto> SaveAsync(
        UpdateAnalyticsSettingsDto request,
        string? updatedBy = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        Validate(request);

        await _gate.WaitAsync(cancellationToken);
        try
        {
            using var scope = _scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            var row = await db.AnalyticsSettings
                .OrderByDescending(s => s.UpdatedAt)
                .FirstOrDefaultAsync(cancellationToken);

            var existingCapi = row != null && !string.IsNullOrWhiteSpace(row.MetaCapiTokenEncrypted)
                ? _encryption.Decrypt(row.MetaCapiTokenEncrypted)
                : string.Empty;
            var existingAds = row != null && !string.IsNullOrWhiteSpace(row.GoogleAdsDeveloperTokenEncrypted)
                ? _encryption.Decrypt(row.GoogleAdsDeveloperTokenEncrypted)
                : string.Empty;

            // An empty submission means "keep the current secret".
            var capiSecret = string.IsNullOrWhiteSpace(request.MetaCapiToken)
                ? existingCapi
                : request.MetaCapiToken.Trim();
            var adsSecret = string.IsNullOrWhiteSpace(request.GoogleAdsDeveloperToken)
                ? existingAds
                : request.GoogleAdsDeveloperToken.Trim();

            if (row == null)
            {
                row = new AnalyticsEntity { Id = Guid.NewGuid() };
                await db.AnalyticsSettings.AddAsync(row, cancellationToken);
            }

            Apply(request, row);
            row.MetaCapiTokenEncrypted = string.IsNullOrEmpty(capiSecret)
                ? string.Empty
                : _encryption.Encrypt(capiSecret);
            row.GoogleAdsDeveloperTokenEncrypted = string.IsNullOrEmpty(adsSecret)
                ? string.Empty
                : _encryption.Encrypt(adsSecret);
            row.UpdatedAt = DateTime.UtcNow;
            row.UpdatedBy = string.IsNullOrWhiteSpace(updatedBy)
                ? null
                : updatedBy[..Math.Min(updatedBy.Length, 256)];

            await db.SaveChangesAsync(cancellationToken);
            var live = BuildLiveSettings(row, capiSecret, adsSecret);
            Publish(live);
            return MapToDto(row);
        }
        finally
        {
            _gate.Release();
        }
    }

    public AnalyticsLiveSettings ResolveLiveSettings()
        => Volatile.Read(ref _liveSettings) ?? BuildLiveSettings(null);

    public async Task<AnalyticsLiveSettings> GetLiveSettingsAsync(CancellationToken cancellationToken = default)
    {
        await InitializeAsync(cancellationToken);
        return ResolveLiveSettings();
    }

    private static void Validate(UpdateAnalyticsSettingsDto request)
    {
        var ga4 = request.Ga4MeasurementId?.Trim() ?? string.Empty;
        if (!string.IsNullOrEmpty(ga4) && !Ga4Pattern.IsMatch(ga4))
            throw new ArgumentException("analytics.validation.ga4Invalid");

        var pixel = request.MetaPixelId?.Trim() ?? string.Empty;
        if (!string.IsNullOrEmpty(pixel) && !PixelPattern.IsMatch(pixel))
            throw new ArgumentException("analytics.validation.pixelInvalid");

        if (request.MetaCapiEnabled)
        {
            if (string.IsNullOrWhiteSpace(pixel))
                throw new ArgumentException("analytics.validation.pixelRequiredForCapi");
        }

        var testCode = request.MetaTestEventCode?.Trim() ?? string.Empty;
        if (testCode.Length > 128)
            throw new ArgumentException("analytics.validation.testCodeTooLong");

        var adsId = request.GoogleAdsConversionId?.Trim() ?? string.Empty;
        if (adsId.Length > 64)
            throw new ArgumentException("analytics.validation.adsIdTooLong");
    }

    private static void Apply(UpdateAnalyticsSettingsDto request, AnalyticsEntity row)
    {
        row.AnalyticsEnabled = request.AnalyticsEnabled;
        row.Ga4MeasurementId = request.Ga4MeasurementId?.Trim() ?? string.Empty;
        row.MetaPixelId = request.MetaPixelId?.Trim() ?? string.Empty;
        row.MetaCapiEnabled = request.MetaCapiEnabled;
        row.MetaTestEventCode = request.MetaTestEventCode?.Trim() ?? string.Empty;
        row.GoogleAdsConversionId = request.GoogleAdsConversionId?.Trim() ?? string.Empty;
    }

    private AnalyticsLiveSettings BuildLiveSettings(
        AnalyticsEntity? row,
        string? capiOverride = null,
        string? adsOverride = null)
    {
        var capiSecret = capiOverride
            ?? (row != null && !string.IsNullOrWhiteSpace(row.MetaCapiTokenEncrypted)
                ? TryDecrypt(row.MetaCapiTokenEncrypted)
                : string.Empty);
        var adsSecret = adsOverride
            ?? (row != null && !string.IsNullOrWhiteSpace(row.GoogleAdsDeveloperTokenEncrypted)
                ? TryDecrypt(row.GoogleAdsDeveloperTokenEncrypted)
                : string.Empty);

        return new AnalyticsLiveSettings
        {
            AnalyticsEnabled = row?.AnalyticsEnabled ?? false,
            Ga4MeasurementId = row?.Ga4MeasurementId ?? string.Empty,
            MetaPixelId = row?.MetaPixelId ?? string.Empty,
            MetaCapiEnabled = row?.MetaCapiEnabled ?? false,
            MetaCapiToken = capiSecret,
            MetaTestEventCode = row?.MetaTestEventCode ?? string.Empty,
            GoogleAdsConversionId = row?.GoogleAdsConversionId ?? string.Empty,
            GoogleAdsDeveloperToken = adsSecret,
        };
    }

    private string TryDecrypt(string encrypted)
    {
        try
        {
            return _encryption.Decrypt(encrypted);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Stored analytics credential cannot be decrypted with the current application secret.");
            return string.Empty;
        }
    }

    private AnalyticsSettingsDto MapToDto(AnalyticsEntity? row)
    {
        var capiConfigured = row != null && !string.IsNullOrWhiteSpace(row.MetaCapiTokenEncrypted);
        var adsConfigured = row != null && !string.IsNullOrWhiteSpace(row.GoogleAdsDeveloperTokenEncrypted);

        return new AnalyticsSettingsDto
        {
            Id = row?.Id ?? Guid.Empty,
            AnalyticsEnabled = row?.AnalyticsEnabled ?? false,
            Ga4MeasurementId = row?.Ga4MeasurementId ?? string.Empty,
            MetaPixelId = row?.MetaPixelId ?? string.Empty,
            MetaCapiEnabled = row?.MetaCapiEnabled ?? false,
            MetaCapiTokenMasked = capiConfigured ? SecretMask : string.Empty,
            MetaCapiTokenConfigured = capiConfigured,
            MetaTestEventCode = row?.MetaTestEventCode ?? string.Empty,
            GoogleAdsConversionId = row?.GoogleAdsConversionId ?? string.Empty,
            GoogleAdsDeveloperTokenMasked = adsConfigured ? SecretMask : string.Empty,
            GoogleAdsDeveloperTokenConfigured = adsConfigured,
            UpdatedAt = row?.UpdatedAt,
            UpdatedBy = row?.UpdatedBy,
        };
    }

    private void Publish(AnalyticsLiveSettings settings)
        => Volatile.Write(ref _liveSettings, settings);
}
