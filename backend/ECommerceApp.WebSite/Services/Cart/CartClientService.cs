using System.Text;
using System.Text.Json;
using ECommerceApp.Application.Common;
using ECommerceApp.Application.Dtos;
using ECommerceApp.WebSite.Helpers;

namespace ECommerceApp.WebSite.Services.Cart;

public class CartClientService : BaseClientService, ICartClientService
{
    public CartClientService(HttpClient httpClient, JsonSerializerOptions jsonSerializerOptions)
        : base(httpClient, jsonSerializerOptions)
    {
    }

    public async Task<Result<CartDto>> GetCartAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync(ApiRoutes.Cart.GetCart);
            var content = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                var cart = JsonSerializer.Deserialize<CartDto>(content, _jsonOptions);
                return Result<CartDto>.SuccessResult(cart!);
            }

            return Result<CartDto>.FailureResult($"خطأ في جلب العربة: {response.StatusCode}");
        }
        catch (Exception ex)
        {
            return Result<CartDto>.FailureResult($"خطأ في الاتصال: {ex.Message}");
        }
    }

    public async Task<Result<CartDto>> AddToCartAsync(AddToCartDto addToCartDto)
    {
        try
        {
            var json = JsonSerializer.Serialize(addToCartDto, _jsonOptions);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(ApiRoutes.Cart.AddItem, content);
            var responseContent = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                var cart = JsonSerializer.Deserialize<CartDto>(responseContent, _jsonOptions);
                return Result<CartDto>.SuccessResult(cart!);
            }

            return Result<CartDto>.FailureResult($"خطأ في إضافة المنتج للعربة: {response.StatusCode}");
        }
        catch (Exception ex)
        {
            return Result<CartDto>.FailureResult($"خطأ في الاتصال: {ex.Message}");
        }
    }

    public async Task<Result<CartDto>> UpdateCartItemAsync(Guid cartItemId, UpdateCartItemDto updateCartItemDto)
    {
        try
        {
            var json = JsonSerializer.Serialize(updateCartItemDto, _jsonOptions);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var url = ApiRoutes.Cart.UpdateItem.Replace("{cartItemId}", cartItemId.ToString());

            var response = await _httpClient.PutAsync(url, content);
            var responseContent = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                var cart = JsonSerializer.Deserialize<CartDto>(responseContent, _jsonOptions);
                return Result<CartDto>.SuccessResult(cart!);
            }

            return Result<CartDto>.FailureResult($"خطأ في تحديث العربة: {response.StatusCode}");
        }
        catch (Exception ex)
        {
            return Result<CartDto>.FailureResult($"خطأ في الاتصال: {ex.Message}");
        }
    }

    public async Task<Result<CartDto>> RemoveCartItemAsync(Guid cartItemId)
    {
        try
        {
            var url = ApiRoutes.Cart.RemoveItem.Replace("{cartItemId}", cartItemId.ToString());
            var response = await _httpClient.DeleteAsync(url);
            var responseContent = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                var cart = JsonSerializer.Deserialize<CartDto>(responseContent, _jsonOptions);
                return Result<CartDto>.SuccessResult(cart!);
            }

            return Result<CartDto>.FailureResult($"خطأ في حذف المنتج من العربة: {response.StatusCode}");
        }
        catch (Exception ex)
        {
            return Result<CartDto>.FailureResult($"خطأ في الاتصال: {ex.Message}");
        }
    }

    public async Task<Result<bool>> ClearCartAsync()
    {
        try
        {
            var response = await _httpClient.DeleteAsync(ApiRoutes.Cart.ClearCart);

            if (response.IsSuccessStatusCode)
            {
                return Result<bool>.SuccessResult(true);
            }

            return Result<bool>.FailureResult($"خطأ في مسح العربة: {response.StatusCode}");
        }
        catch (Exception ex)
        {
            return Result<bool>.FailureResult($"خطأ في الاتصال: {ex.Message}");
        }
    }

    public async Task<Result<bool>> IsProductInCartAsync(Guid productId)
    {
        try
        {
            var userid = await AppHelper.GetCurrentUserIdFromToken();
            if (userid == Guid.Empty)
            {
                return Result<bool>.SuccessResult(false); ;
            }

            var url = ApiRoutes.Cart.IsProductInCart.Replace("{productId}", productId.ToString());
            var response = await _httpClient.GetAsync(url);
            var content = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                var isInCart = JsonSerializer.Deserialize<bool>(content, _jsonOptions);
                return Result<bool>.SuccessResult(isInCart);
            }

            return Result<bool>.FailureResult($"خطأ في التحقق من وجود المنتج في العربة: {response.StatusCode}");
        }
        catch (Exception ex)
        {
            return Result<bool>.FailureResult($"خطأ في الاتصال: {ex.Message}");
        }
    }
}