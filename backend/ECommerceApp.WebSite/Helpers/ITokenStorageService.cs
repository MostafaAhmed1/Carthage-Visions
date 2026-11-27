namespace ECommerceApp.WebSite.Helpers;

public interface ITokenStorageService
{
    Task SaveTokensAsync(string accessToken, string refreshToken, DateTime expiration);
    Task<(string AccessToken, string RefreshToken, DateTime Expiration)> GetTokensAsync();
    Task<bool> IsTokenExpiredAsync();
    Task ClearTokensAsync();
}
