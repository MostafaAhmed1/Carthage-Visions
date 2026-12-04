using ECommerceApp.Application.Common;
using ECommerceApp.Application.Dtos;
using ECommerceApp.WebSite.Helpers;
using ECommerceApp.Domain.Enums;
using System.Text;
using System.Text.Json;
using ECommerceApp.Application.Dtos.Common;
using System.Net.Http.Json;

namespace ECommerceApp.WebSite.Services.Orders;

public class OrderClientService : BaseClientService, IOrderClientService
{
    public OrderClientService(HttpClient httpClient, JsonSerializerOptions jsonOptions) : base(httpClient, jsonOptions)
    {
    }

    public async Task<Result<List<OrderDto>>> GetUserOrdersAsync(Guid userId)
    {
        try
        {
            var response = await _httpClient.GetAsync(
                ApiRoutes.Orders.GetUserOrders.Replace("{userId}", userId.ToString()));
            
            if (!response.IsSuccessStatusCode)
            {
                var errorText = await response.Content.ReadAsStringAsync();
                return Result<List<OrderDto>>.FailureResult($"Failed to get orders: {errorText}");
            }

            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<Result<List<OrderDto>>>(content, _jsonOptions);

            return result ?? Result<List<OrderDto>>.FailureResult("Failed to deserialize response.");
        }
        catch (Exception ex)
        {
            return Result<List<OrderDto>>.FailureResult($"Error getting orders: {ex.Message}");
        }
    }

    public async Task<Result<OrderDto>> CreateOrderAsync(CreateOrderDto createOrderDto)
    {
        try
        {
            var json = JsonSerializer.Serialize(createOrderDto, _jsonOptions);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            
            var response = await _httpClient.PostAsync(ApiRoutes.Orders.CreateOrder, content);
            
            if (!response.IsSuccessStatusCode)
            {
                var errorText = await response.Content.ReadAsStringAsync();
                return Result<OrderDto>.FailureResult($"خطأ في إنشاء الطلب: {errorText}");
            }
            
            var responseContent = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<Result<OrderDto>>(responseContent, _jsonOptions);

            return result ?? Result<OrderDto>.FailureResult("فشل في تحليل الاستجابة");
        }
        catch (Exception ex)
        {
            return Result<OrderDto>.FailureResult($"خطأ في إنشاء الطلب: {ex.Message}");
        }
    }

    public async Task<Result<OrderDto>> GetOrderByIdAsync(Guid orderId)
    {
        try
        {
            var response = await _httpClient.GetAsync(
                ApiRoutes.Orders.GetById.Replace("{orderId}", orderId.ToString()));
            
            if (!response.IsSuccessStatusCode)
            {
                var errorText = await response.Content.ReadAsStringAsync();
                return Result<OrderDto>.FailureResult($"فشل في جلب الطلب: {errorText}");
            }

            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<Result<OrderDto>>(content, _jsonOptions);

            return result ?? Result<OrderDto>.FailureResult("فشل في تحليل الاستجابة");
        }
        catch (Exception ex)
        {
            return Result<OrderDto>.FailureResult($"خطأ في جلب الطلب: {ex.Message}");
        }
    }

    public async Task<Result<PaginatedList<OrderDto>>> GetAllOrdersAsync(int pageIndex = 1, int pageSize = 10)
    {
        try
        {
            var response = await _httpClient.GetAsync($"{ApiRoutes.Orders.GetAllOrders}?pageIndex={pageIndex}&pageSize={pageSize}");
            if (response.IsSuccessStatusCode)
            {
                var orders = await response.Content.ReadFromJsonAsync<PaginatedList<OrderDto>>(_jsonOptions);
                return Result<PaginatedList<OrderDto>>.SuccessResult(orders!);
            }
            return Result<PaginatedList<OrderDto>>.FailureResult($"فشل في جلب الطلبات\n{response}");
        }
        catch (Exception ex)
        {
            return Result<PaginatedList<OrderDto>>.FailureResult($"خطأ: {ex.Message}");
        }
    }

    public async Task<Result<OrderDto>> UpdateOrderStatusAsync(Guid orderId, OrderStatus status)
    {
        try
        {
            var response = await _httpClient.PutAsync(
                ApiRoutes.Orders.UpdateOrderStatus.Replace("{id}", orderId.ToString()) + $"?status={status}", 
                null);
            
            if (!response.IsSuccessStatusCode)
            {
                var errorText = await response.Content.ReadAsStringAsync();
                return Result<OrderDto>.FailureResult($"Failed to update order status: {errorText}");
            }

            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<Result<OrderDto>>(content, _jsonOptions);

            return result ?? Result<OrderDto>.FailureResult("Failed to deserialize response.");
        }
        catch (Exception ex)
        {
            return Result<OrderDto>.FailureResult($"Error updating order status: {ex.Message}");
        }
    }

    public async Task<Result<OrderDto>> UpdatePaymentStatusAsync(Guid orderId, PaymentStatus status)
    {
        try
        {
            var response = await _httpClient.PutAsync(
                ApiRoutes.Orders.UpdatePaymentStatus.Replace("{id}", orderId.ToString()) + $"?status={status}",
                null);

            if (!response.IsSuccessStatusCode)
            {
                var errorText = await response.Content.ReadAsStringAsync();
                return Result<OrderDto>.FailureResult($"Failed to update payment status: {errorText}");
            }

            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<Result<OrderDto>>(content, _jsonOptions);

            return result ?? Result<OrderDto>.FailureResult("Failed to deserialize response.");
        }
        catch (Exception ex)
        {
            return Result<OrderDto>.FailureResult($"Error updating payment status: {ex.Message}");
        }
    }

    public async Task<Result<bool>> CancelOrderAsync(Guid orderId)
    {
        try
        {
            var response = await _httpClient.PutAsync(
                ApiRoutes.Orders.CancelOrder.Replace("{id}", orderId.ToString()), null);
            
            if (!response.IsSuccessStatusCode)
            {
                var errorText = await response.Content.ReadAsStringAsync();
                return Result<bool>.FailureResult($"فشل في إلغاء الطلب: {response.ReasonPhrase}");
            }

            return Result<bool>.SuccessResult(true);
        }
        catch (Exception ex)
        {
            return Result<bool>.FailureResult($"خطأ في إلغاء الطلب: {ex.Message}");
        }
    }

}