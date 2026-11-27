using Blazored.LocalStorage;

namespace ECommerceApp.WebSite.Helpers;

public class TokenStorageService : ITokenStorageService
{
    private readonly ILocalStorageService _localStorage;

    public TokenStorageService(ILocalStorageService localStorage)
    {
        _localStorage = localStorage;
    }

    public async Task SaveTokensAsync(string accessToken, string refreshToken, DateTime expiration)
    {
        await _localStorage.SetItemAsync("access_token", accessToken);
        await _localStorage.SetItemAsync("refresh_token", refreshToken);
        await _localStorage.SetItemAsync("token_expiration", expiration);

        Console.WriteLine("Saving tokens to local storage...");
    }

    public async Task<(string AccessToken, string RefreshToken, DateTime Expiration)> GetTokensAsync()
    {
        var accessToken = await _localStorage.GetItemAsync<string>("access_token");
        var refreshToken = await _localStorage.GetItemAsync<string>("refresh_token");
        var expiration = await _localStorage.GetItemAsync<DateTime>("token_expiration");

        return (accessToken, refreshToken, expiration);
    }

    public async Task ClearTokensAsync()
    {
        await _localStorage.RemoveItemAsync("access_token");
        await _localStorage.RemoveItemAsync("refresh_token");
        await _localStorage.RemoveItemAsync("token_expiration");
    }

    public async Task<bool> IsTokenExpiredAsync()
    {
        var expiration = await _localStorage.GetItemAsync<DateTime>("token_expiration");

        Console.WriteLine($"Checking if token is expired. {expiration == default || expiration < DateTime.UtcNow}");

        return expiration == default || expiration < DateTime.UtcNow;
    }
}
