using System.Net.Http.Json;
using System.Text.Json;
using ECommerceApp.Application.Common;
using ECommerceApp.Application.Dtos;
using ECommerceApp.WebSite.Helpers;

namespace ECommerceApp.WebSite.Services.Payments;

public class PaymentClientService : BaseClientService, IPaymentClientService
{
    public PaymentClientService(HttpClient httpClient, JsonSerializerOptions jsonOptions) : base(httpClient, jsonOptions)
    {
    }

    public async Task<Result<string>> CreatePaymentAsync(OrderDto order)
    {
        var paymentRequest = new
        {
            CartId = order.Id.ToString(),
            Amount = order.TotalAmount,
            Description = $"طلب رقم {order.OrderNumber}",
            Currency = "",
            CallbackUrl = "",
            ReturnUrl = "",
        };

        using var request = new HttpRequestMessage(HttpMethod.Post, ApiRoutes.Payments.AmwalPayRequest)
        {
            Content = JsonContent.Create(paymentRequest)
        };
        if (!request.Headers.Contains("Idempotency-Key") &&
            !_httpClient.DefaultRequestHeaders.Contains("Idempotency-Key"))
        {
            request.Headers.TryAddWithoutValidation("Idempotency-Key", Guid.NewGuid().ToString());
        }

        var response = await _httpClient.SendAsync(request);
        var result = await response.Content.ReadFromJsonAsync<JsonElement>();

        if (result.TryGetProperty("redirectUrl", out var redirectUrl))
        {
            // Redirect لصفحة الدفع على AmwalPay
            //Navigation.NavigateTo($"/payment-result?tranRef={OrderId}");
            return Result<string>.SuccessResult(redirectUrl.GetString());
        }
        else
        {
            return Result<string>.FailureResult("Error - 133 0260");
        }
    }

    public async Task<Result<List<PaymentDto>>> GetUserPaymentsAsync(Guid userId)
    {
        try
        {
            var response = await _httpClient.GetAsync(
                ApiRoutes.Payments.GetUserPayments.Replace("{userId}", userId.ToString()));
            
            if (!response.IsSuccessStatusCode)
            {
                var errorText = await response.Content.ReadAsStringAsync();
                return Result<List<PaymentDto>>.FailureResult($"Failed to get payments: {errorText}");
            }

            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<Result<List<PaymentDto>>>(content, _jsonOptions);

            return result ?? Result<List<PaymentDto>>.FailureResult("Failed to deserialize response.");
        }
        catch (Exception ex)
        {
            return Result<List<PaymentDto>>.FailureResult($"Error getting payments: {ex.Message}");
        }
    }

    public async Task<Result<PaymentDto>> VerifyPaymentAsync(string transactionRef)
    {
        try
        {
            var response = await _httpClient.PostAsync(
                ApiRoutes.Payments.VerifyPayment.Replace("{transactionRef}", transactionRef), null);
            
            if (!response.IsSuccessStatusCode)
            {
                var errorText = await response.Content.ReadAsStringAsync();
                return Result<PaymentDto>.FailureResult($"Failed to verify payment: {errorText}");
            }

            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<Result<PaymentDto>>(content, _jsonOptions);

            return result ?? Result<PaymentDto>.FailureResult("Failed to deserialize response.");
        }
        catch (Exception ex)
        {
            return Result<PaymentDto>.FailureResult($"Error verifying payment: {ex.Message}");
        }
    }
}