using System.Text;
using System.Text.Json;
using ECommerceApp.Application.Common;
using ECommerceApp.Application.Dtos.Contact;
using ECommerceApp.WebSite.Helpers;

namespace ECommerceApp.WebSite.Services.Contact;

public class ContactSettingsClientService : BaseClientService, IContactSettingsClientService
{
    public ContactSettingsClientService(HttpClient httpClient, JsonSerializerOptions jsonOptions)
        : base(httpClient, jsonOptions)
    {
    }

    public async Task<Result<ContactSettingsDto>?> GetOwnerContactAsync()
    {
        var response = await _httpClient.GetAsync(ApiRoutes.Contact.OwnerContact);
        return await ReadResultAsync(response);
    }

    public async Task<Result<ContactSettingsDto>?> SaveOwnerContactAsync(UpdateContactSettingsDto request)
    {
        ArgumentNullException.ThrowIfNull(request);

        var json = JsonSerializer.Serialize(request, _jsonOptions);
        using var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await _httpClient.PutAsync(ApiRoutes.Contact.OwnerContact, content);
        return await ReadResultAsync(response);
    }

    private async Task<Result<ContactSettingsDto>?> ReadResultAsync(HttpResponseMessage response)
    {
        var payload = await response.Content.ReadAsStringAsync();
        if (string.IsNullOrWhiteSpace(payload))
        {
            return response.IsSuccessStatusCode
                ? Result<ContactSettingsDto>.FailureResult("تعذّر قراءة ردّ الخادم.")
                : Result<ContactSettingsDto>.FailureResult($"خطأ في الاتصال ({response.StatusCode})");
        }

        var result = JsonSerializer.Deserialize<Result<ContactSettingsDto>>(payload, _jsonOptions);
        if (result != null || response.IsSuccessStatusCode)
            return result;

        return Result<ContactSettingsDto>.FailureResult($"خطأ في الاتصال ({response.StatusCode})");
    }
}
