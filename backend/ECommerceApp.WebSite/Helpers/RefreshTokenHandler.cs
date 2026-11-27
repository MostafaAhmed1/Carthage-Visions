using ECommerceApp.Application.Common;
using ECommerceApp.Application.Dtos.Auth;
using ECommerceApp.WebSite.Helpers;
using Microsoft.AspNetCore.Components;
using System.Diagnostics;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace ECommerceApp.WebSite.Services.Auth
{
    public class RefreshTokenHandler : DelegatingHandler
    {
        private readonly ITokenStorageService _tokenStorage;
        private readonly JsonSerializerOptions _jsonOptions;
        private readonly NavigationManager _navigationManager;
        private readonly IHttpClientFactory _httpClientFactory;
        private static readonly SemaphoreSlim _refreshSemaphore = new(1, 1);
        private static bool _isRefreshing = false;

        public RefreshTokenHandler(ITokenStorageService tokenStorage,
            JsonSerializerOptions jsonOptions,
            NavigationManager navigationManager,
            IHttpClientFactory httpClientFactory)
        {
            _tokenStorage = tokenStorage;
            _jsonOptions = jsonOptions;
            _navigationManager = navigationManager;
            _httpClientFactory = httpClientFactory;
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Console.WriteLine($"Request URL: {request.RequestUri}");

            // تجنب refresh token requests من المرور عبر هذا الـ handler
            if (request.RequestUri?.AbsolutePath.Contains("refresh-token") == true)
            {
                // إذا كان الطلب هو لتحديث التوكن، نتركه يمر بدون معالجة
                Console.WriteLine("Skipping refresh token handler for refresh-token request.");
                return await base.SendAsync(request, cancellationToken);
            }

            // 1. إضافة التوكن الحالي
            Console.WriteLine("Adding access token to request headers.");
            var tokens = await _tokenStorage.GetTokensAsync();
            if (!string.IsNullOrWhiteSpace(tokens.AccessToken))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", tokens.AccessToken);
            }

            // 2. إرسال الطلب
            Console.WriteLine($"Sending request to {request.RequestUri}");
            var response = await base.SendAsync(request, cancellationToken);

            // 3. في حالة Unauthorized، محاولة تحديث التوكن
            Console.WriteLine($"Response status code: {response.StatusCode} - {tokens.RefreshToken}");
            if (response.StatusCode == HttpStatusCode.Unauthorized && !string.IsNullOrWhiteSpace(tokens.RefreshToken))
            {
                Console.WriteLine("Response status code is Unauthorized.");
                await _refreshSemaphore.WaitAsync(cancellationToken);
                try
                {
                    Console.WriteLine($"Starting token refresh process. IsRefreshing: {_isRefreshing}");
                    if (_isRefreshing)
                    {
                        // انتظار انتهاء عملية التحديث الجارية
                        await Task.Delay(100, cancellationToken);
                        var newTokens = await _tokenStorage.GetTokensAsync();
                        if (newTokens.AccessToken != tokens.AccessToken)
                        {
                            // تم تحديث التوكن، إعادة المحاولة
                            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", newTokens.AccessToken);
                            response.Dispose();
                            return await base.SendAsync(request, cancellationToken);
                        }
                    }
                    else
                    {
                        _isRefreshing = true;
                        var refreshResult = await RefreshTokenAsync(tokens.RefreshToken);
                        
                        if (refreshResult)
                        {
                            // تم التحديث بنجاح، إعادة إرسال الطلب الأصلي
                            var updatedTokens = await _tokenStorage.GetTokensAsync();
                            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", updatedTokens.AccessToken);
                            response.Dispose();
                            return await base.SendAsync(request, cancellationToken);
                        }
                        else
                        {
                            // فشل التحديث، تسجيل الخروج
                            Console.WriteLine("Refresh token failed. Logging out.");
                            await PerformLogout();
                        }
                    }
                }
                finally
                {
                    _isRefreshing = false;
                    _refreshSemaphore.Release();
                }
            }

            Console.WriteLine($"Returning response with status code: {response.StatusCode}");
            return response;
        }

        private async Task<bool> RefreshTokenAsync(string refreshToken)
        {
            try
            {
                // استخدام HttpClient منفصل لتجنب الدخول في حلقة لا نهائية
                using var httpClient = _httpClientFactory.CreateClient();
                httpClient.BaseAddress = new Uri(ApiRoutes.BaseUrl);

                // إعداد التوكن في الهيدر
                Console.WriteLine("Preparing to refresh token.");

                var response = await httpClient.PostAsJsonAsync(ApiRoutes.Auth.RefreshToken, refreshToken);

                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"Refresh token failed: {response.StatusCode}");
                    return false;
                }

                var content = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<Result<AuthResponseDto>>(content, _jsonOptions);

                if (result?.Success == true && result.Data != null)
                {
                    await _tokenStorage.SaveTokensAsync(result.Data.Token, result.Data.RefreshToken, result.Data.Expiration);
                    Console.WriteLine("Token refreshed successfully");
                    return true;
                }

                Console.WriteLine($"Refresh token result failed: {result?.Message}");
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Refresh token exception: {ex.Message}");
                return false;
            }
        }

        private async Task PerformLogout()
        {
            await _tokenStorage.ClearTokensAsync();
            _navigationManager.NavigateTo("/login", forceLoad: true);
        }
    }
}
