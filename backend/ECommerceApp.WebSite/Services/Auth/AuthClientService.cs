using System.Net.Http.Json;
using ECommerceApp.Application.Common;
using ECommerceApp.Application.Dtos.Auth;
using ECommerceApp.Application.Dtos;
using ECommerceApp.WebSite.Helpers;
using System.Text.Json;
using ECommerceApp.WebSite.Services.Cart;

namespace ECommerceApp.WebSite.Services.Auth
{
    public class AuthClientService : BaseClientService, IAuthClientService
    {
        private readonly ITokenStorageService _tokenStorage;
        private readonly ICartStateService _cartStateService;

        public AuthClientService(
            HttpClient httpClient,
            JsonSerializerOptions jsonOptions,
            ICartStateService cartStateService,
            ITokenStorageService tokenStorage
            )
            : base(httpClient, jsonOptions)
        {
            _cartStateService = cartStateService;
            _tokenStorage = tokenStorage;
        }

        public async Task<Result<AuthResponseDto>> RegisterAsync(CreateUserDto model)
        {
            var response = await _httpClient.PostAsJsonAsync(ApiRoutes.Auth.Register, model);

            if (!response.IsSuccessStatusCode)
            {
                var errorText = await response.Content.ReadAsStringAsync();
                return Result<AuthResponseDto>.FailureResult($"Registration failed: {errorText}");
            }

            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<Result<AuthResponseDto>>(content, _jsonOptions);

            if (result == null || !result.Success)
                return Result<AuthResponseDto>.FailureResult(result?.Message ?? "Registration failed.");

            // Save tokens to local storage
            await _tokenStorage.SaveTokensAsync(result.Data.Token, result.Data.RefreshToken, result.Data.Expiration);

            return result;
        }

        public async Task<Result<AuthResponseDto>> LoginAsync(LoginDto model)
        {
            var response = await _httpClient.PostAsJsonAsync(ApiRoutes.Auth.Login, model);

            if (!response.IsSuccessStatusCode)
            {
                var errorText = await response.Content.ReadAsStringAsync();
                return Result<AuthResponseDto>.FailureResult($"Login failed: {errorText}");
            }

            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<Result<AuthResponseDto>>(content, _jsonOptions);

            if (result == null || !result.Success)
                return Result<AuthResponseDto>.FailureResult(result?.Message ?? "Login failed.");

            // Save tokens
            await _tokenStorage.SaveTokensAsync(result.Data.Token, result.Data.RefreshToken, result.Data.Expiration);

            return result;
        }

        public async Task LogoutAsync()
        {
            var tokens = await _tokenStorage.GetTokensAsync();

            // Revoke the refresh token while its bearer is still available.
            if (!string.IsNullOrWhiteSpace(tokens.RefreshToken))
            {
                try
                {
                    await _httpClient.PostAsJsonAsync(ApiRoutes.Auth.RevokeToken, tokens.RefreshToken);
                }
                catch
                {
                    // Continue; the cookie session revocation below is authoritative.
                }
            }

            // The cv_sid cookie is the only identity truth. Revoke it before
            // clearing local state so sign-out cannot fall back to a session
            // that is still registered on the server.
            try
            {
                await _httpClient.PostAsync(ApiRoutes.Auth.SessionRevoke, null);
            }
            catch
            {
                // The server may be unreachable; still drop every local claim.
            }

            await _tokenStorage.ClearTokensAsync();

            // Clear cart state
            _cartStateService.ClearCart();
        }

        public async Task<bool> RefreshTokenAsync()
        {
            var tokens = await _tokenStorage.GetTokensAsync();
            if (string.IsNullOrWhiteSpace(tokens.RefreshToken))
                return false;

            var response = await _httpClient.PostAsJsonAsync(ApiRoutes.Auth.RefreshToken, tokens.RefreshToken);

            if (!response.IsSuccessStatusCode)
                return false;

            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<Result<AuthResponseDto>>(content, _jsonOptions);

            if (result == null || !result.Success)
                return false;

            await _tokenStorage.SaveTokensAsync(result.Data.Token, result.Data.RefreshToken, result.Data.Expiration);

            return true;
        }

        // Password Reset Methods
        public async Task<Result<bool>> ForgotPasswordAsync(ForgotPasswordDto model)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync(ApiRoutes.Auth.ForgotPassword, model);

                if (!response.IsSuccessStatusCode)
                {
                    var errorText = await response.Content.ReadAsStringAsync();
                    return Result<bool>.FailureResult($"Forgot password failed: {errorText}");
                }

                var content = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<Result<bool>>(content, _jsonOptions);

                return result ?? Result<bool>.FailureResult("Forgot password failed.");
            }
            catch (Exception ex)
            {
                return Result<bool>.FailureResult($"Error: {ex.Message}");
            }
        }

        public async Task<Result<bool>> VerifyResetCodeAsync(VerifyResetCodeDto model)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync(ApiRoutes.Auth.VerifyResetCode, model);

                if (!response.IsSuccessStatusCode)
                {
                    var errorText = await response.Content.ReadAsStringAsync();
                    var res = JsonSerializer.Deserialize<Result<bool>>(errorText, _jsonOptions);
                    return Result<bool>.FailureResult(res?.Message ?? "Verify reset code failed.");
                }

                var content = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<Result<bool>>(content, _jsonOptions);

                return result ?? Result<bool>.FailureResult("Verify reset code failed.");
            }
            catch (Exception ex)
            {
                return Result<bool>.FailureResult($"Error: {ex.Message}");
            }
        }

        public async Task<Result<bool>> ResetPasswordAsync(ResetPasswordDto model)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync(ApiRoutes.Auth.ResetPassword, model);

                if (!response.IsSuccessStatusCode)
                {
                    var errorText = await response.Content.ReadAsStringAsync();
                    var res = JsonSerializer.Deserialize<Result<bool>>(errorText, _jsonOptions);
                    return Result<bool>.FailureResult(res?.Message ?? "Reset password failed.");
                }

                var content = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<Result<bool>>(content, _jsonOptions);

                return result ?? Result<bool>.FailureResult("Reset password failed.");
            }
            catch (Exception ex)
            {
                return Result<bool>.FailureResult($"Error: {ex.Message}");
            }
        }

        public async Task<Result<bool>> ResetPasswordWithTokenAsync(ResetPasswordWithTokenDto model)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync(ApiRoutes.Auth.ResetPasswordWithToken, model);

                if (!response.IsSuccessStatusCode)
                {
                    var errorText = await response.Content.ReadAsStringAsync();
                    var res = JsonSerializer.Deserialize<Result<bool>>(errorText, _jsonOptions);
                    return Result<bool>.FailureResult(res?.Message ?? "Reset password with token failed.");
                }

                var content = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<Result<bool>>(content, _jsonOptions);

                return result ?? Result<bool>.FailureResult("Reset password with token failed.");
            }
            catch (Exception ex)
            {
                return Result<bool>.FailureResult($"Error: {ex.Message}");
            }
        }

    }
}
