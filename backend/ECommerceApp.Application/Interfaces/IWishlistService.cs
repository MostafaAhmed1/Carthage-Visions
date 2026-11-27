using ECommerceApp.Application.Dtos;

namespace ECommerceApp.Application.Interfaces
{
    public interface IWishlistService
    {
        Task<WishlistDto> GetUserWishlistAsync(Guid userId);
        Task<bool> AddProductToWishlistAsync(Guid userId, Guid productId);
        Task<bool> RemoveProductFromWishlistAsync(Guid userId, Guid productId);
        Task<bool> ClearWishlistAsync(Guid userId);
        Task<bool> IsProductInWishlistAsync(Guid userId, Guid productId);
    }
}