using Blazored.LocalStorage;

namespace ECommerceApp.WebSite.Helpers;

/// <summary>
/// The three token keys are a secondary cache only. They are returned solely
/// after GET /api/Auth/session confirms the current server-side session row.
/// </summary>
public class TokenStorageService : ITokenStorageService
{
    private const string AccessTokenKey = "access_token";
    private const string RefreshTokenKey = "refresh_token";
    private const string ExpirationKey = "token_expiration";

    private readonly ILocalStorageService _localStorage;
    private readonly ISessionStateService _sessionState;

    public TokenStorageService(ILocalStorageService localStorage, ISessionStateService sessionState)
    {
        _localStorage = localStorage;
        _sessionState = sessionState;
    }

    public async Task SaveTokensAsync(string accessToken, string refreshToken, DateTime expiration)
    {
        await _localStorage.SetItemAsync(AccessTokenKey, accessToken);
        await _localStorage.SetItemAsync(RefreshTokenKey, refreshToken);
        await _localStorage.SetItemAsync(ExpirationKey, expiration);
    }

    public async Task<(string AccessToken, string RefreshToken, DateTime Expiration)> GetTokensAsync()
    {
        var session = await _sessionState.EnsureAsync();
        if (session is null)
        {
            await ClearTokensAsync();
            return (string.Empty, string.Empty, default);
        }

        var accessToken = await _localStorage.GetItemAsync<string>(AccessTokenKey) ?? string.Empty;
        var refreshToken = await _localStorage.GetItemAsync<string>(RefreshTokenKey) ?? string.Empty;
        var expiration = await _localStorage.GetItemAsync<DateTime>(ExpirationKey);

        return (accessToken, refreshToken, expiration);
    }

    public async Task ClearTokensAsync()
    {
        await _localStorage.RemoveItemAsync(AccessTokenKey);
        await _localStorage.RemoveItemAsync(RefreshTokenKey);
        await _localStorage.RemoveItemAsync(ExpirationKey);
        await _sessionState.InvalidateAsync();
    }

    public async Task<bool> IsTokenExpiredAsync()
    {
        var session = await _sessionState.EnsureAsync();
        if (session is null) return true;

        var expiration = await _localStorage.GetItemAsync<DateTime>(ExpirationKey);
        return expiration == default || expiration < DateTime.UtcNow;
    }
}
