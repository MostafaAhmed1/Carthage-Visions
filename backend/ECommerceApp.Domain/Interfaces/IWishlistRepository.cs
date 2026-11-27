using ECommerceApp.Domain.Entities;

namespace ECommerceApp.Domain.Interfaces;

public interface IWishlistRepository : IGenericRepository<Wishlist>
{
    Task<Wishlist> GetUserWishlistAsync(Guid userId);
    Task<Wishlist> GetWishlistWithItemsAsync(Guid id);
    Task<bool> RemoveProductFromWishlistAsync(Guid userId, Guid productId);
    Task<bool> IsProductInWishlistAsync(Guid userId, Guid productId);
}