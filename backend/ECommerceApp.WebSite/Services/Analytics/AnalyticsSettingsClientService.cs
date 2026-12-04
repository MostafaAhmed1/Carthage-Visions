using System.Text;
using System.Text.Json;
using ECommerceApp.Application.Common;
using ECommerceApp.Application.Dtos.Analytics;
using ECommerceApp.WebSite.Helpers;

namespace ECommerceApp.WebSite.Services.Analytics;

public class AnalyticsSettingsClientService : BaseClientService, IAnalyticsSettingsClientService
{
    public AnalyticsSettingsClientService(HttpClient httpClient, JsonSerializerOptions jsonOptions)
        : base(httpClient, jsonOptions)
    {
    }

    public async Task<Result<AnalyticsSettingsDto>?> GetOwnerAnalyticsAsync()
    {
        var response = await _httpClient.GetAsync(ApiRoutes.Analytics.OwnerAnalytics);
        return await ReadResultAsync(response);
    }

    public async Task<Result<AnalyticsSettingsDto>?> SaveOwnerAnalyticsAsync(UpdateAnalyticsSettingsDto request)
    {
        ArgumentNullException.ThrowIfNull(request);

        var json = JsonSerializer.Serialize(request, _jsonOptions);
        using var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await _httpClient.PutAsync(ApiRoutes.Analytics.OwnerAnalytics, content);
        return await ReadResultAsync(response);
    }

    private async Task<Result<AnalyticsSettingsDto>?> ReadResultAsync(HttpResponseMessage response)
    {
        var payload = await response.Content.ReadAsStringAsync();
        if (string.IsNullOrWhiteSpace(payload))
        {
            return response.IsSuccessStatusCode
                ? Result<AnalyticsSettingsDto>.FailureResult("تعذّر قراءة ردّ الخادم.")
                : Result<AnalyticsSettingsDto>.FailureResult($"خطأ في الاتصال ({response.StatusCode})");
        }

        var result = JsonSerializer.Deserialize<Result<AnalyticsSettingsDto>>(payload, _jsonOptions);
        if (result != null || response.IsSuccessStatusCode)
            return result;

        return Result<AnalyticsSettingsDto>.FailureResult($"خطأ في الاتصال ({response.StatusCode})");
    }
}
