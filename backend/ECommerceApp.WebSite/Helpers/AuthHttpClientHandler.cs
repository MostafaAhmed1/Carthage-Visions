using System.Net.Http.Headers;

namespace ECommerceApp.WebSite.Helpers;

public class AuthHttpClientHandler : DelegatingHandler
{
    private readonly ITokenStorageService _localStorage;

    public AuthHttpClientHandler(ITokenStorageService localStorage)
    {
        _localStorage = localStorage;
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        Console.WriteLine($"Request URL: {request.RequestUri}");

        if (!request.Headers.Contains("X-Request-Id"))
        {
            request.Headers.TryAddWithoutValidation("X-Request-Id", Guid.NewGuid().ToString("N"));
        }

        // تجنب إضافة التوكن للـ auth endpoints
        if (request.RequestUri?.AbsolutePath.Contains("/api/Auth/") == true)
        {
            Console.WriteLine("go directly to the original request.");
            return await base.SendAsync(request, cancellationToken);
        }

        var token = await _localStorage.GetTokensAsync();

        if (!string.IsNullOrWhiteSpace(token.AccessToken))
        {
            // إزالة Bearer إذا كان موجود في التوكن المحفوظ
            token.AccessToken = token.AccessToken.Replace("Bearer ", "").Trim('"');
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token.AccessToken);
        }

        return await base.SendAsync(request, cancellationToken);
    }
}
