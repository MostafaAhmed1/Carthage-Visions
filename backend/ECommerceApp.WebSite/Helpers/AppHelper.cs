using ECommerceApp.WebSite.Services.Auth;
using ECommerceApp.WebSite.Services.Users;
using System.Text.Json;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Components;

namespace ECommerceApp.WebSite.Helpers;

public static class AppHelper
{
    private static NavigationManager Navigation;
    private static ITokenStorageService TokenStorage;
    private static IUserClientService UserService;
    private static IAuthClientService AuthService;
    private static JsonSerializerOptions JsonOptions;

    public static void Initialize(
        NavigationManager navigation,
        ITokenStorageService tokenStorage,
        IUserClientService userService,
        IAuthClientService authService,
        JsonSerializerOptions jsonOptions)
    {
        Navigation = navigation;
        TokenStorage = tokenStorage;
        UserService = userService;
        AuthService = authService;
        JsonOptions = jsonOptions;
    }

    public static string GetImageUrl(string imageUrl)
    {
        if (string.IsNullOrEmpty(imageUrl)) 
            return "/images/logo.png";
            
        if (imageUrl.StartsWith("http")) 
            return imageUrl;
        
        return $"{ApiRoutes.BaseUrl}{imageUrl}"; 
    }
    
    public static async Task<Guid> GetCurrentUserIdFromToken()
    {
        try
        {
            var tokens = await TokenStorage.GetTokensAsync();
            if (string.IsNullOrWhiteSpace(tokens.AccessToken))
                return Guid.Empty;

            Console.WriteLine($"token: {tokens.AccessToken}");

            var handler = new JwtSecurityTokenHandler();
            var jsonToken = handler.ReadJwtToken(tokens.AccessToken);
            
            var userIdClaim = jsonToken.Claims.FirstOrDefault(x => x.Type == "sub" || x.Type == "userId" || x.Type == ClaimTypes.NameIdentifier)?.Value;
            
            if (Guid.TryParse(userIdClaim, out var userId))
            {
                return userId;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error parsing token: {ex.Message}");
        }
        
        return Guid.Empty;
    }

    public static async Task<string> GetCurrentUserRoleFromToken()
    {
        try
        {
            var tokens = await TokenStorage.GetTokensAsync();
            if (string.IsNullOrWhiteSpace(tokens.AccessToken))
                return string.Empty;

            var handler = new JwtSecurityTokenHandler();
            var jsonToken = handler.ReadJwtToken(tokens.AccessToken);

            var roleClaim = jsonToken.Claims.FirstOrDefault(x => x.Type == ClaimTypes.Role)?.Value;
            return roleClaim ?? string.Empty;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error parsing token for role: {ex.Message}");
            return string.Empty;
        }
    }
}