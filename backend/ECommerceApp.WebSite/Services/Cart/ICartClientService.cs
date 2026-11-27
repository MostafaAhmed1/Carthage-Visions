using ECommerceApp.Application.Common;
using ECommerceApp.Application.Dtos;

namespace ECommerceApp.WebSite.Services.Cart;

public interface ICartClientService
{
    Task<Result<CartDto>> GetCartAsync();
    Task<Result<CartDto>> AddToCartAsync(AddToCartDto addToCartDto);
    Task<Result<CartDto>> UpdateCartItemAsync(Guid cartItemId, UpdateCartItemDto updateCartItemDto);
    Task<Result<CartDto>> RemoveCartItemAsync(Guid cartItemId);
    Task<Result<bool>> ClearCartAsync();
    Task<Result<bool>> IsProductInCartAsync(Guid productId);
}