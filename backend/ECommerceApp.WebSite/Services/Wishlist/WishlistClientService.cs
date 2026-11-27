using System.Text.Json;
using ECommerceApp.Application.Common;
using ECommerceApp.Application.Dtos;
using ECommerceApp.WebSite.Helpers;

namespace ECommerceApp.WebSite.Services.Wishlist;

public class WishlistClientService : BaseClientService, IWishlistClientService
{
    public WishlistClientService(HttpClient httpClient, JsonSerializerOptions jsonOptions) : base(httpClient, jsonOptions)
    {
    }

    public async Task<Result<WishlistDto>> GetByUserIdAsync(Guid userId)
    {
        try
        {
            var response = await _httpClient.GetAsync(
                ApiRoutes.Wishlist.GetByUserId.Replace("{userId}", userId.ToString()));
            
            if (!response.IsSuccessStatusCode)
            {
                var errorText = await response.Content.ReadAsStringAsync();
                return Result<WishlistDto>.FailureResult($"Failed to get wishlist: {errorText}");
            }

            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<Result<WishlistDto>>(content, _jsonOptions);

            return result ?? Result<WishlistDto>.FailureResult("Failed to deserialize response.");
        }
        catch (Exception ex)
        {
            return Result<WishlistDto>.FailureResult($"Error getting wishlist: {ex.Message}");
        }
    }

    public async Task<Result<bool>> AddProductAsync(Guid userId, Guid productId)
    {
        try
        {
            var response = await _httpClient.PostAsync(
                ApiRoutes.Wishlist.AddProduct
                    .Replace("{userId}", userId.ToString())
                    .Replace("{productId}", productId.ToString()), null);
            
            if (!response.IsSuccessStatusCode)
            {
                var errorText = await response.Content.ReadAsStringAsync();
                return Result<bool>.FailureResult($"Failed to add product to wishlist: {errorText}");
            }

            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<Result<bool>>(content, _jsonOptions);

            return result ?? Result<bool>.FailureResult("Failed to deserialize response.");
        }
        catch (Exception ex)
        {
            return Result<bool>.FailureResult($"Error adding product to wishlist: {ex.Message}");
        }
    }

    public async Task<Result<bool>> RemoveProductAsync(Guid userId, Guid productId)
    {
        try
        {
            var response = await _httpClient.DeleteAsync(
                ApiRoutes.Wishlist.RemoveProduct
                    .Replace("{userId}", userId.ToString())
                    .Replace("{productId}", productId.ToString()));
            
            if (!response.IsSuccessStatusCode)
            {
                var errorText = await response.Content.ReadAsStringAsync();
                return Result<bool>.FailureResult($"Failed to remove product from wishlist: {errorText}");
            }

            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<Result<bool>>(content, _jsonOptions);

            return result ?? Result<bool>.FailureResult("Failed to deserialize response.");
        }
        catch (Exception ex)
        {
            return Result<bool>.FailureResult($"Error removing product from wishlist: {ex.Message}");
        }
    }

    public async Task<Result<bool>> IsProductInWishlistAsync(Guid userId, Guid productId)
    {
        try
        {
            var response = await _httpClient.GetAsync(
                ApiRoutes.Wishlist.IsProductInWishlist
                    .Replace("{userId}", userId.ToString())
                    .Replace("{productId}", productId.ToString()));
            
            if (!response.IsSuccessStatusCode)
            {
                return Result<bool>.SuccessResult(false);
            }

            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<Result<bool>>(content, _jsonOptions);

            return result ?? Result<bool>.SuccessResult(false);
        }
        catch (Exception ex)
        {
            return Result<bool>.FailureResult($"Error checking wishlist: {ex.Message}");
        }
    }

    public async Task<Result<bool>> RemoveItemAsync(Guid itemId)
    {
        try
        {
            var response = await _httpClient.DeleteAsync(
                ApiRoutes.Wishlist.RemoveItem.Replace("{itemId}", itemId.ToString()));
            
            if (!response.IsSuccessStatusCode)
            {
                var errorText = await response.Content.ReadAsStringAsync();
                return Result<bool>.FailureResult($"Failed to remove item: {errorText}");
            }

            return Result<bool>.SuccessResult(true);
        }
        catch (Exception ex)
        {
            return Result<bool>.FailureResult($"Error removing item: {ex.Message}");
        }
    }

    public async Task<Result<bool>> ClearWishlistAsync(Guid userId)
    {
        try
        {
            var response = await _httpClient.DeleteAsync(
                ApiRoutes.Wishlist.ClearWishlist.Replace("{userId}", userId.ToString()));
            
            if (!response.IsSuccessStatusCode)
            {
                var errorText = await response.Content.ReadAsStringAsync();
                return Result<bool>.FailureResult($"Failed to clear wishlist: {errorText}");
            }

            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<Result<bool>>(content, _jsonOptions);

            return result ?? Result<bool>.FailureResult("Failed to deserialize response.");
        }
        catch (Exception ex)
        {
            return Result<bool>.FailureResult($"Error clearing wishlist: {ex.Message}");
        }
    }
}