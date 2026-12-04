using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using ECommerceApp.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace ECommerceApp.Infrastructure.Services;

/// <summary>
/// Sends server-side Purchase events to Meta. Reads the live analytics snapshot;
/// no-ops when CAPI is disabled or unconfigured. Never throws to callers and
/// never logs tokens or raw PII — emails/phones are SHA-256 hashed per Meta spec.
/// </summary>
public sealed class MetaConversionsService : IMetaConversionsService
{
    private readonly HttpClient _http;
    private readonly IAnalyticsSettingsService _settings;
    private readonly ILogger<MetaConversionsService> _logger;

    public MetaConversionsService(
        HttpClient http,
        IAnalyticsSettingsService settings,
        ILogger<MetaConversionsService> logger)
    {
        _http = http;
        _settings = settings;
        _logger = logger;
    }

    public async Task TrackPurchaseAsync(
        string orderNumber,
        decimal value,
        string currency,
        string? eventId = null,
        string? userEmail = null,
        string? userPhone = null,
        string? fbp = null,
        string? fbc = null,
        CancellationToken cancellationToken = default)
    {
        AnalyticsLiveSnapshot snapshot;
        try
        {
            var live = await _settings.GetLiveSettingsAsync(cancellationToken);
            snapshot = new AnalyticsLiveSnapshot(
                live.AnalyticsEnabled,
                live.MetaPixelId,
                live.MetaCapiEnabled,
                live.MetaCapiToken,
                live.MetaTestEventCode);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Meta CAPI skipped: analytics settings unavailable.");
            return;
        }

        if (!snapshot.Enabled || !snapshot.CapiEnabled)
            return;
        if (string.IsNullOrWhiteSpace(snapshot.PixelId) || string.IsNullOrWhiteSpace(snapshot.Token))
            return;

        var userData = new Dictionary<string, object>();
        var emailHash = Hash(userEmail);
        if (emailHash != null) userData["em"] = new[] { emailHash };
        var phoneHash = Hash(NormalizePhone(userPhone));
        if (phoneHash != null) userData["ph"] = new[] { phoneHash };
        // Meta browser identifiers: plain strings (not arrays) per CAPI spec.
        if (!string.IsNullOrWhiteSpace(fbp)) userData["fbp"] = fbp.Trim();
        if (!string.IsNullOrWhiteSpace(fbc)) userData["fbc"] = fbc.Trim();

        // access_token travels in the POST body (never in the query string):
        // the repo regression guard forbids token-in-query everywhere, and
        // Meta accepts the token as a body parameter.
        var payload = new Dictionary<string, object?>
        {
            ["access_token"] = snapshot.Token,
            ["data"] = new[]
            {
                new Dictionary<string, object?>
                {
                    ["event_name"] = "Purchase",
                    ["event_time"] = DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
                    ["event_id"] = string.IsNullOrWhiteSpace(eventId) ? orderNumber : eventId,
                    ["action_source"] = "website",
                    ["user_data"] = userData,
                    ["custom_data"] = new Dictionary<string, object>
                    {
                        ["order_id"] = orderNumber,
                        ["value"] = value,
                        ["currency"] = string.IsNullOrWhiteSpace(currency) ? "OMR" : currency,
                    },
                },
            },
        };

        if (!string.IsNullOrWhiteSpace(snapshot.TestCode))
            payload["test_event_code"] = snapshot.TestCode;

        try
        {
            using var request = new HttpRequestMessage(
                HttpMethod.Post,
                $"https://graph.facebook.com/v21.0/{snapshot.PixelId}/events");
            request.Content = JsonContent.Create(payload);
            using var response = await _http.SendAsync(request, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                var body = await response.Content.ReadAsStringAsync(cancellationToken);
                _logger.LogWarning("Meta CAPI Purchase rejected ({Status}) for order {Order}.", (int)response.StatusCode, orderNumber);
                _logger.LogDebug("Meta CAPI rejection body: {Body}", Truncate(body, 500));
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Meta CAPI Purchase failed for order {Order}.", orderNumber);
        }
    }

    private sealed record AnalyticsLiveSnapshot(
        bool Enabled, string PixelId, bool CapiEnabled, string Token, string TestCode);

    private static string? NormalizePhone(string? phone)
    {
        if (string.IsNullOrWhiteSpace(phone)) return null;
        var digits = new string(phone.Where(char.IsDigit).ToArray());
        return string.IsNullOrEmpty(digits) ? null : digits;
    }

    private static string? Hash(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;
        var normalized = value.Trim().ToLowerInvariant();
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(normalized));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }

    private static string Truncate(string value, int max)
        => value.Length <= max ? value : value[..max];
}
