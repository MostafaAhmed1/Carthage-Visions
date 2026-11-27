using ECommerceApp.Domain.Entities;
using ECommerceApp.Domain.Interfaces;
using ECommerceApp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ECommerceApp.Infrastructure.Repositories
{
    public class WishlistRepository : GenericRepository<Wishlist>, IWishlistRepository
    {
        public WishlistRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<Wishlist> GetUserWishlistAsync(Guid userId)
        {
            if (userId == Guid.Empty) 
                return null;

            return await _context.Wishlists
                .Include(w => w.Items)
                    .ThenInclude(wi => wi.Product)
                    .ThenInclude(p => p.Images)
                .FirstOrDefaultAsync(w => w.UserId == userId);
        }

        public Task<Wishlist> GetWishlistWithItemsAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> IsProductInWishlistAsync(Guid userId, Guid productId)
        {
            var wishlist = await GetUserWishlistAsync(userId);
            if (wishlist == null) return false;

            return wishlist.Items.Any(wi => wi.ProductId == productId);
        }

        public async Task<bool> RemoveProductFromWishlistAsync(Guid userId, Guid productId)
        {
            var wishlist = await GetUserWishlistAsync(userId);
            if (wishlist == null) return false;

            var wishlistItem = wishlist.Items
                .FirstOrDefault(wi => wi.ProductId == productId);

            if (wishlistItem == null) return false;

            wishlist.Items.Remove(wishlistItem);
            await _context.SaveChangesAsync();
            return true;
        }


    }
}