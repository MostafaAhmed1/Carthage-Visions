using System.Globalization;
using System.Net.Mail;
using ECommerceApp.Application.Dtos.StorePaymentSettings;
using ECommerceApp.Application.Interfaces;
using ECommerceApp.Application.Settings;
using ECommerceApp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using StoreSettingsEntity = ECommerceApp.Domain.Entities.StorePaymentSettings;

namespace ECommerceApp.Infrastructure.Services;

/// <summary>
/// Loads owner settings once and keeps an immutable in-memory snapshot for payment
/// operations. Reads for the admin UI go to the database so the owner always sees
/// the authoritative persisted values.
/// </summary>
public sealed class StorePaymentSettingsService : IStorePaymentSettingsService
{
    private const string SecretMask = "********";

    private readonly AmwalPaySettings _options;
    private readonly PaymentSettingsEncryption _encryption;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<StorePaymentSettingsService> _logger;
    private readonly SemaphoreSlim _gate = new(1, 1);
    private AmwalPayLiveSettings? _liveSettings;

    public StorePaymentSettingsService(
        IOptions<AmwalPaySettings> options,
        IOptions<AuthSettings> authOptions,
        IServiceScopeFactory scopeFactory,
        ILogger<StorePaymentSettingsService> logger)
    {
        _options = options.Value;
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

            StoreSettingsEntity? row = null;
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                row = await db.StorePaymentSettings
                    .AsNoTracking()
                    .OrderByDescending(s => s.UpdatedAt)
                    .FirstOrDefaultAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Could not load persisted AmwalPay settings; using configuration defaults.");
            }

            Publish(BuildLiveSettings(row));
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task<StorePaymentSettingsDto> GetAsync(CancellationToken cancellationToken = default)
    {
        StoreSettingsEntity? row = null;
        try
        {
            using var scope = _scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            row = await db.StorePaymentSettings
                .AsNoTracking()
                .OrderByDescending(s => s.UpdatedAt)
                .FirstOrDefaultAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Could not read persisted AmwalPay settings; returning resolved defaults.");
        }

        return MapToDto(row);
    }

    public async Task<StorePaymentSettingsDto> SaveAsync(
        UpdateStorePaymentSettingsDto request,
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

            var row = await db.StorePaymentSettings
                .OrderByDescending(s => s.UpdatedAt)
                .FirstOrDefaultAsync(cancellationToken);

            var existingSecret = row != null && !string.IsNullOrWhiteSpace(row.SecureHashKeyEncrypted)
                ? _encryption.Decrypt(row.SecureHashKeyEncrypted)
                : _options.SecureHashKey.Trim();

            // An empty submission means "keep the current secret".
            var secret = string.IsNullOrWhiteSpace(request.SecureHashKey)
                ? existingSecret
                : request.SecureHashKey.Trim();

            if (string.IsNullOrWhiteSpace(secret))
                throw new ArgumentException("settings.validation.hashRequired");

            if (row == null)
            {
                row = new StoreSettingsEntity { Id = Guid.NewGuid() };
                await db.StorePaymentSettings.AddAsync(row, cancellationToken);
            }

            Apply(request, row);
            row.SecureHashKeyEncrypted = _encryption.Encrypt(secret);
            row.UpdatedAt = DateTime.UtcNow;
            row.UpdatedBy = string.IsNullOrWhiteSpace(updatedBy)
                ? null
                : updatedBy[..Math.Min(updatedBy.Length, 256)];

            await db.SaveChangesAsync(cancellationToken);
            Publish(BuildLiveSettings(row, secret));
            return MapToDto(row);
        }
        finally
        {
            _gate.Release();
        }
    }

    public AmwalPayLiveSettings ResolveLiveSettings()
        => Volatile.Read(ref _liveSettings) ?? BuildLiveSettings(null);

    public async Task<AmwalPayLiveSettings> GetLiveSettingsAsync(CancellationToken cancellationToken = default)
    {
        await InitializeAsync(cancellationToken);
        return ResolveLiveSettings();
    }

    private static void Validate(UpdateStorePaymentSettingsDto request)
    {
        if (!int.TryParse(request.MerchantId?.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out var merchantId) || merchantId <= 0)
            throw new ArgumentException("settings.validation.merchantIdNumeric");

        if (!int.TryParse(request.TerminalId?.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out var terminalId) || terminalId <= 0)
            throw new ArgumentException("settings.validation.terminalIdNumeric");

        if (!string.IsNullOrWhiteSpace(request.SecureHashKey))
        {
            try
            {
                var bytes = Convert.FromHexString(request.SecureHashKey.Trim());
                if (bytes.Length == 0)
                    throw new FormatException();
            }
            catch (FormatException)
            {
                throw new ArgumentException("settings.validation.hashHex");
            }
        }

        ValidateAbsoluteUrl("BaseUrl", request.BaseUrl);
        ValidateAbsoluteUrl("CheckoutScriptUrl", request.CheckoutScriptUrl);
        ValidateAbsoluteUrl("ReturnUrl", request.ReturnUrl);
        ValidateAbsoluteUrl("CancelUrl", request.CancelUrl);

        if (request.CurrencyId <= 0)
            throw new ArgumentException("settings.validation.currencyInvalid");

        if (request.PaymentViewType < 0)
            throw new ArgumentException("settings.validation.paymentViewInvalid");

        if (string.IsNullOrWhiteSpace(request.NotificationEmail))
            throw new ArgumentException("settings.validation.emailRequired");

        try
        {
            _ = new MailAddress(request.NotificationEmail.Trim());
        }
        catch (FormatException)
        {
            throw new ArgumentException("settings.validation.emailInvalid");
        }
    }

    private static void ValidateAbsoluteUrl(string field, string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return;

        if (!Uri.TryCreate(value.Trim(), UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps) ||
            string.IsNullOrWhiteSpace(uri.Host))
        {
            throw new ArgumentException($"settings.validation.absoluteUrl.{field}");
        }
    }

    /// <summary>
    /// Environment files often ship the hex color quoted. Store only a clean
    /// #RRGGBB or #RGB value so the checkout script receives valid CSS.
    /// </summary>
    private static string NormalizePrimaryColor(string? value)
    {
        var color = (value ?? string.Empty).Trim().Trim('"').Trim('\'').Trim();
        if (string.IsNullOrWhiteSpace(color)) return "#7F22FF";
        if (!color.StartsWith('#')) color = "#" + color;
        if (color.Length is not (4 or 7)) return "#7F22FF";

        for (var i = 1; i < color.Length; i++)
            if (!char.IsAsciiHexDigit(color[i])) return "#7F22FF";

        return color.ToUpperInvariant();
    }

    private static void Apply(UpdateStorePaymentSettingsDto request, StoreSettingsEntity row)
    {
        row.UseTestEnvironment = request.UseTestEnvironment;
        row.MerchantId = request.MerchantId?.Trim() ?? string.Empty;
        row.TerminalId = request.TerminalId?.Trim() ?? string.Empty;
        row.BaseUrl = NormalizeEnvironmentUrl(
            request.BaseUrl,
            request.UseTestEnvironment,
            AmwalPayEndpoints.TestBaseUrl,
            AmwalPayEndpoints.ProductionBaseUrl);
        row.CheckoutScriptUrl = NormalizeEnvironmentUrl(
            request.CheckoutScriptUrl,
            request.UseTestEnvironment,
            AmwalPayEndpoints.TestCheckoutScriptUrl,
            AmwalPayEndpoints.ProductionCheckoutScriptUrl);
        row.CurrencyId = request.CurrencyId;
        row.LanguageId = request.LanguageId;
        row.PaymentViewType = request.PaymentViewType;
        row.PrimaryColor = NormalizePrimaryColor(request.PrimaryColor);
        row.ReturnUrl = request.ReturnUrl?.Trim() ?? string.Empty;
        row.CancelUrl = request.CancelUrl?.Trim() ?? string.Empty;
        row.NotificationEmail = request.NotificationEmail.Trim();
        row.OrderNotificationsEnabled = request.OrderNotificationsEnabled;
        row.PaymentNotificationsEnabled = request.PaymentNotificationsEnabled;
        row.LowStockNotificationsEnabled = request.LowStockNotificationsEnabled;
    }

    /// <summary>
    /// Switching environment always selects that environment's endpoints, even if
    /// the submitted URL still points at the previously selected environment.
    /// </summary>
    private static string NormalizeEnvironmentUrl(
        string? value,
        bool useTestEnvironment,
        string testUrl,
        string productionUrl)
    {
        var candidate = value?.Trim() ?? string.Empty;
        var expected = useTestEnvironment ? testUrl : productionUrl;
        var opposite = useTestEnvironment ? productionUrl : testUrl;

        return string.IsNullOrWhiteSpace(candidate) ||
               string.Equals(candidate.TrimEnd('/'), opposite.TrimEnd('/'), StringComparison.OrdinalIgnoreCase)
            ? expected
            : candidate;
    }

    private AmwalPayLiveSettings BuildLiveSettings(StoreSettingsEntity? row, string? decryptedKeyOverride = null)
    {
        var useTestEnvironment = row?.UseTestEnvironment ?? _options.UseTestEnvironment;
        var secret = decryptedKeyOverride
                     ?? (row != null
                         ? _encryption.Decrypt(row.SecureHashKeyEncrypted)
                         : _options.SecureHashKey.Trim());

        return new AmwalPayLiveSettings
        {
            UseTestEnvironment = useTestEnvironment,
            MerchantId = row?.MerchantId ?? _options.MerchantId,
            TerminalId = row?.TerminalId ?? _options.TerminalId,
            SecureHashKey = secret,
            BaseUrl = ResolveBaseUrl(row),
            WebhookBaseUrl = row?.BaseUrl ?? _options.WebhookBaseUrl,
            CheckoutScriptUrl = ResolveCheckoutScriptUrl(row),
            InitializePaymentPath = _options.InitializePaymentPath,
            VerificationPath = _options.VerificationPath,
            CurrencyId = row?.CurrencyId ?? _options.CurrencyId,
            LanguageId = row != null ? row.LanguageId : _options.EffectiveLanguage,
            PaymentViewType = row?.PaymentViewType ?? _options.PaymentViewType,
            PrimaryColor = string.IsNullOrWhiteSpace(row?.PrimaryColor) ? _options.PrimaryColor : row.PrimaryColor,
            ReturnUrl = row != null ? row.ReturnUrl : _options.ReturnUrl,
            CancelUrl = row != null ? row.CancelUrl : _options.CancelUrl,
            CallbackUrl = _options.CallbackUrl,
            CloudNotificationUrl = _options.CloudNotificationUrl
        };
    }

    private string ResolveNotificationEmail(StoreSettingsEntity? row)
    {
        if (!string.IsNullOrWhiteSpace(row?.NotificationEmail)) return row.NotificationEmail.Trim();

        var configured = Environment.GetEnvironmentVariable("EmailSettings__AdminEmail");
        return string.IsNullOrWhiteSpace(configured)
            ? "carthage.consult9@gmail.com"
            : configured.Trim();
    }

    private string ResolveBaseUrl(StoreSettingsEntity? row)
    {
        var useTestEnvironment = row?.UseTestEnvironment ?? _options.UseTestEnvironment;
        var configured = row?.BaseUrl;

        if (string.IsNullOrWhiteSpace(configured) && _options.UseTestEnvironment == useTestEnvironment)
            configured = _options.EffectiveBaseUrl;

        return string.IsNullOrWhiteSpace(configured)
            ? (useTestEnvironment ? AmwalPayEndpoints.TestBaseUrl : AmwalPayEndpoints.ProductionBaseUrl)
            : configured.Trim().TrimEnd('/');
    }

    private string ResolveCheckoutScriptUrl(StoreSettingsEntity? row)
    {
        var useTestEnvironment = row?.UseTestEnvironment ?? _options.UseTestEnvironment;
        var configured = row?.CheckoutScriptUrl;

        if (string.IsNullOrWhiteSpace(configured) && _options.UseTestEnvironment == useTestEnvironment)
            configured = _options.CheckoutScriptUrl;

        return string.IsNullOrWhiteSpace(configured)
            ? (useTestEnvironment ? AmwalPayEndpoints.TestCheckoutScriptUrl : AmwalPayEndpoints.ProductionCheckoutScriptUrl)
            : configured.Trim();
    }

    private StorePaymentSettingsDto MapToDto(StoreSettingsEntity? row)
    {
        var configured = row != null
            ? !string.IsNullOrWhiteSpace(row.SecureHashKeyEncrypted)
            : !string.IsNullOrWhiteSpace(_options.SecureHashKey);

        return new StorePaymentSettingsDto
        {
            Id = row?.Id ?? Guid.Empty,
            UseTestEnvironment = row?.UseTestEnvironment ?? _options.UseTestEnvironment,
            MerchantId = row?.MerchantId ?? _options.MerchantId,
            TerminalId = row?.TerminalId ?? _options.TerminalId,
            SecureHashKeyMasked = configured ? SecretMask : string.Empty,
            SecureHashKeyConfigured = configured,
            BaseUrl = ResolveBaseUrl(row),
            CheckoutScriptUrl = ResolveCheckoutScriptUrl(row),
            CurrencyId = row?.CurrencyId ?? _options.CurrencyId,
            LanguageId = row != null ? row.LanguageId : _options.EffectiveLanguage,
            PaymentViewType = row?.PaymentViewType ?? _options.PaymentViewType,
            PrimaryColor = string.IsNullOrWhiteSpace(row?.PrimaryColor) ? _options.PrimaryColor : row.PrimaryColor,
            ReturnUrl = row != null ? row.ReturnUrl : _options.ReturnUrl,
            CancelUrl = row != null ? row.CancelUrl : _options.CancelUrl,
            NotificationEmail = ResolveNotificationEmail(row),
            OrderNotificationsEnabled = row?.OrderNotificationsEnabled ?? true,
            PaymentNotificationsEnabled = row?.PaymentNotificationsEnabled ?? true,
            LowStockNotificationsEnabled = row?.LowStockNotificationsEnabled ?? true,
            UpdatedAt = row?.UpdatedAt,
            UpdatedBy = row?.UpdatedBy
        };
    }

    private void Publish(AmwalPayLiveSettings settings)
        => Volatile.Write(ref _liveSettings, settings);
}
