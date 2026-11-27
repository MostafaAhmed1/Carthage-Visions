using System.Text;
using System.Text.Json;
using ECommerceApp.Application.Common;
using ECommerceApp.Application.Dtos.StorePaymentSettings;
using ECommerceApp.WebSite.Helpers;

namespace ECommerceApp.WebSite.Services.StoreSettings;

public class StoreSettingsClientService : BaseClientService, IStoreSettingsClientService
{
    public StoreSettingsClientService(HttpClient httpClient, JsonSerializerOptions jsonOptions)
        : base(httpClient, jsonOptions)
    {
    }

    public async Task<Result<StorePaymentSettingsDto>?> GetOwnerAmwalPayAsync()
    {
        var response = await _httpClient.GetAsync(ApiRoutes.StoreSettings.OwnerAmwalPay);
        return await ReadResultAsync(response);
    }

    public async Task<Result<StorePaymentSettingsDto>?> SaveOwnerAmwalPayAsync(UpdateStorePaymentSettingsDto request)
    {
        ArgumentNullException.ThrowIfNull(request);

        var json = JsonSerializer.Serialize(request, _jsonOptions);
        using var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await _httpClient.PutAsync(ApiRoutes.StoreSettings.OwnerAmwalPay, content);
        return await ReadResultAsync(response);
    }

    private async Task<Result<StorePaymentSettingsDto>?> ReadResultAsync(HttpResponseMessage response)
    {
        var payload = await response.Content.ReadAsStringAsync();
        if (string.IsNullOrWhiteSpace(payload))
        {
            return response.IsSuccessStatusCode
                ? Result<StorePaymentSettingsDto>.FailureResult("لم يتم إرجاع بيانات الإعدادات.")
                : Result<StorePaymentSettingsDto>.FailureResult($"فشل الطلب ({response.StatusCode})");
        }

        var result = JsonSerializer.Deserialize<Result<StorePaymentSettingsDto>>(payload, _jsonOptions);
        if (result != null || response.IsSuccessStatusCode)
            return result;

        return Result<StorePaymentSettingsDto>.FailureResult($"فشل الطلب ({response.StatusCode})");
    }
}
