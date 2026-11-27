using ECommerceApp.Application.DTOs;
using ECommerceApp.Application.Common;
using ECommerceApp.WebSite.Helpers;
using System.Net.Http.Json;
using System.Text.Json;

namespace ECommerceApp.WebSite.Services.Email
{
    public class EmailClientService : BaseClientService, IEmailClientService
    {
        public EmailClientService(HttpClient httpClient, JsonSerializerOptions jsonOptions)
            : base(httpClient, jsonOptions)
        {
        }

        public async Task<Result<bool>> SendContactFormAsync(ContactEmailDto contactDto)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync(ApiRoutes.Email.Contact, contactDto, _jsonOptions);

                if (response.IsSuccessStatusCode)
                {
                    return Result<bool>.SuccessResult(true);
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return Result<bool>.FailureResult("فشل في إرسال الرسالة");
                }
            }
            catch (Exception ex)
            {
                return Result<bool>.FailureResult("حدث خطأ أثناء إرسال الرسالة");
            }
        }
    }
}