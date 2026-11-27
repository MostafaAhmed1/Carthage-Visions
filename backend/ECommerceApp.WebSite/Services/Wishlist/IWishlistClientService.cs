using ECommerceApp.Application.Common;
using ECommerceApp.Application.Dtos;

namespace ECommerceApp.WebSite.Services.Wishlist;

public interface IWishlistClientService
{
    Task<Result<WishlistDto>> GetByUserIdAsync(Guid userId);
    Task<Result<bool>> AddProductAsync(Guid userId, Guid productId);
    Task<Result<bool>> RemoveProductAsync(Guid userId, Guid productId);
    Task<Result<bool>> RemoveItemAsync(Guid itemId);
    Task<Result<bool>> IsProductInWishlistAsync(Guid userId, Guid productId);
    Task<Result<bool>> ClearWishlistAsync(Guid userId);
}