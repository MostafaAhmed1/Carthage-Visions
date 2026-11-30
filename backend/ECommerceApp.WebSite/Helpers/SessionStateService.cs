using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Blazored.LocalStorage;
using ECommerceApp.Application.Dtos.Auth;

namespace ECommerceApp.WebSite.Helpers;

/// <summary>
/// Fetches GET /api/Auth/session with a fresh X-Request-Id and the cached
/// revision as If-Match. A 409 means the local cache is stale: it is discarded
/// and the authoritative row is read again without a precondition.
/// </summary>
public class SessionStateService : ISessionStateService
{
    private const string CacheKey = "cv_session_revision";
    private const string RoleKey = "cv_session_role";
    private const string LangKey = "cv_session_lang";

    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILocalStorageService _localStorage;
    private readonly JsonSerializerOptions _jsonOptions;
    private readonly SemaphoreSlim _gate = new(1, 1);
    private SessionSnapshotDto? _snapshot;

    public SessionStateService(
        IHttpClientFactory httpClientFactory,
        ILocalStorageService localStorage,
        JsonSerializerOptions jsonOptions)
    {
        _httpClientFactory = httpClientFactory;
        _localStorage = localStorage;
        _jsonOptions = jsonOptions;
    }

    public async Task<SessionSnapshotDto?> EnsureAsync(CancellationToken cancellationToken = default)
    {
        if (_snapshot is not null) return _snapshot;

        await _gate.WaitAsync(cancellationToken);
        try
        {
            if (_snapshot is not null) return _snapshot;

            var cachedRevision = await ReadCachedRevisionAsync(cancellationToken);
            var snapshot = await ReadFromServerAsync(cachedRevision, cancellationToken);
            if (snapshot is null)
            {
                await ClearCacheAsync();
                return null;
            }

            _snapshot = snapshot;
            await WriteCacheAsync(snapshot, cancellationToken);
            return snapshot;
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task InvalidateAsync()
    {
        _snapshot = null;
        await ClearCacheAsync();
    }

    private async Task<SessionSnapshotDto?> ReadFromServerAsync(
        string? revision,
        CancellationToken cancellationToken)
    {
        // Plain client: no Auth/Refresh handlers, otherwise the session read
        // would depend on the very token cache it is supposed to validate.
        using var client = _httpClientFactory.CreateClient();
        client.BaseAddress = new Uri(ApiRoutes.BaseUrl);

        using var request = new HttpRequestMessage(HttpMethod.Get, ApiRoutes.Auth.Session);
        request.Headers.TryAddWithoutValidation("X-Request-Id", Guid.NewGuid().ToString("N"));
        if (!string.IsNullOrWhiteSpace(revision))
        {
            request.Headers.TryAddWithoutValidation("If-Match", $"\"{revision}\"");
        }

        var response = await client.SendAsync(request, cancellationToken);

        if (response.StatusCode == HttpStatusCode.Conflict)
        {
            await ClearCacheAsync();
            if (string.IsNullOrEmpty(revision)) return null;
            return await ReadFromServerAsync(null, cancellationToken);
        }

        if (response.StatusCode == HttpStatusCode.Unauthorized ||
            response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        if (!response.IsSuccessStatusCode) return null;

        return await response.Content.ReadFromJsonAsync<SessionSnapshotDto>(_jsonOptions, cancellationToken);
    }

    private async Task<string?> ReadCachedRevisionAsync(CancellationToken cancellationToken)
    {
        try
        {
            return await _localStorage.GetItemAsync<string>(CacheKey, cancellationToken);
        }
        catch
        {
            return null;
        }
    }

    private async Task WriteCacheAsync(SessionSnapshotDto snapshot, CancellationToken cancellationToken)
    {
        try
        {
            await _localStorage.SetItemAsync(CacheKey, snapshot.Revision, cancellationToken);
            await _localStorage.SetItemAsync(RoleKey, snapshot.Role, cancellationToken);
            await _localStorage.SetItemAsync(LangKey, snapshot.Lang, cancellationToken);
        }
        catch
        {
            // Restricted storage must not block the authoritative in-memory value.
        }
    }

    private async Task ClearCacheAsync()
    {
        _snapshot = null;
        try
        {
            await _localStorage.RemoveItemAsync(CacheKey);
            await _localStorage.RemoveItemAsync(RoleKey);
            await _localStorage.RemoveItemAsync(LangKey);
        }
        catch
        {
            // Ignore restricted-storage failures.
        }
    }
}
