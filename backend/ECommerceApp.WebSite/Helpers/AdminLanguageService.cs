using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.JSInterop;

namespace ECommerceApp.WebSite.Helpers;

/// <summary>
/// Loads the two admin dictionaries and follows the signed session language.
/// Direction stays the exclusive responsibility of the shell writer in
/// wwwroot/index.html, so every reload re-derives it from the server row.
/// </summary>
public sealed class AdminLanguageService : IAdminLanguageService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ISessionStateService _sessions;
    private readonly IJSRuntime _js;
    private readonly JsonSerializerOptions _jsonOptions;
    private readonly SemaphoreSlim _gate = new(1, 1);

    private Dictionary<string, string> _ar = new(StringComparer.Ordinal);
    private Dictionary<string, string> _en = new(StringComparer.Ordinal);
    private Dictionary<string, string> _current = new(StringComparer.Ordinal);
    private bool _initialized;

    public AdminLanguageService(
        IHttpClientFactory httpClientFactory,
        ISessionStateService sessions,
        IJSRuntime js,
        JsonSerializerOptions jsonOptions)
    {
        _httpClientFactory = httpClientFactory;
        _sessions = sessions;
        _js = js;
        _jsonOptions = jsonOptions;
    }

    public string Lang { get; private set; } = "ar";

    public bool IsRtl => Lang == "ar";

    public string T(string key) => _current.TryGetValue(key, out var value) ? value : key;

    /// <summary>
    /// Server messages remain Arabic in the Arabic UI. In English, a known
    /// message is translated; an untranslated Arabic message degrades to one
    /// neutral English sentence instead of leaking Arabic copy.
    /// </summary>
    public string Display(string? message)
    {
        if (string.IsNullOrWhiteSpace(message)) return string.Empty;
        if (_current.TryGetValue(message, out var translated)) return translated;
        if (IsRtl || !HasArabic(message)) return message;
        return _current.TryGetValue("common.error", out var fallback) ? fallback : "Something went wrong";
    }

    private static bool HasArabic(string value) => value.Any(c => c is >= '\u0600' and <= '\u06FF');

    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        if (_initialized) return;

        await _gate.WaitAsync(cancellationToken);
        try
        {
            if (_initialized) return;

            var shellLang = await ReadShellAsync();
            var snapshot = await _sessions.EnsureAsync(cancellationToken);
            Lang = Normalize(shellLang?.Lang ?? snapshot?.Lang ?? "ar");

            await LoadDictionariesAsync(cancellationToken);
            _current = Lang == "en" ? _en : _ar;
            _initialized = true;
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task<bool> SetLanguageAsync(string lang, CancellationToken cancellationToken = default)
    {
        var next = Normalize(lang);
        if (next == Lang) return true;

        var snapshot = await _sessions.EnsureAsync(cancellationToken);
        var revision = snapshot?.Revision;
        if (string.IsNullOrWhiteSpace(revision))
        {
            revision = (await ReadShellAsync())?.Revision;
        }

        using var client = _httpClientFactory.CreateClient();
        client.BaseAddress = new Uri(ApiRoutes.BaseUrl);

        using var request = new HttpRequestMessage(HttpMethod.Post, ApiRoutes.Auth.SessionLanguage)
        {
            Content = JsonContent.Create(new { lang = next }, options: _jsonOptions),
        };
        request.Headers.TryAddWithoutValidation("X-Request-Id", Guid.NewGuid().ToString("N"));
        if (!string.IsNullOrWhiteSpace(revision))
        {
            request.Headers.TryAddWithoutValidation("If-Match", $"\"{revision}\"");
        }

        var response = await client.SendAsync(request, cancellationToken);
        if (response.StatusCode == HttpStatusCode.Conflict)
        {
            // A stale revision is discarded; the caller re-reads the row.
            await _sessions.InvalidateAsync();
            return false;
        }

        if (!response.IsSuccessStatusCode) return false;

        await _sessions.InvalidateAsync();
        Lang = next;
        if (_ar.Count == 0 || _en.Count == 0) await LoadDictionariesAsync(cancellationToken);
        _current = next == "en" ? _en : _ar;
        return true;
    }

    private async Task LoadDictionariesAsync(CancellationToken cancellationToken)
    {
        using var client = _httpClientFactory.CreateClient();
        client.BaseAddress = new Uri(ApiRoutes.BaseUrl);

        _ar = await GetDictionaryAsync(client, "i18n/admin-ar.json", cancellationToken);
        _en = await GetDictionaryAsync(client, "i18n/admin-en.json", cancellationToken);
    }

    /// <summary>
    /// Revalidates on every load so a fresh deployment can never run against a
    /// cached dictionary from an earlier build.
    /// </summary>
    private async Task<Dictionary<string, string>> GetDictionaryAsync(
        HttpClient client,
        string path,
        CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, path);
        request.Headers.CacheControl = new CacheControlHeaderValue { NoCache = true };
        using var response = await client.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<Dictionary<string, string>>(
                   _jsonOptions, cancellationToken)
               ?? new Dictionary<string, string>(StringComparer.Ordinal);
    }

    private async Task<ShellState?> ReadShellAsync()
    {
        try
        {
            await using var module = await _js.InvokeAsync<IJSObjectReference>("import", "./js/adminShell.js");
            return await module.InvokeAsync<ShellState>("read");
        }
        catch
        {
            // A failed read falls back to the signed server snapshot.
            return null;
        }
    }

    private static string Normalize(string? lang) =>
        string.Equals(lang, "en", StringComparison.OrdinalIgnoreCase) ? "en" : "ar";

    private sealed class ShellState
    {
        [JsonPropertyName("lang")]
        public string? Lang { get; set; }

        [JsonPropertyName("revision")]
        public string? Revision { get; set; }
    }
}
