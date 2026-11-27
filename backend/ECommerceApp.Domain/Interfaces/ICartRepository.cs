using ECommerceApp.Domain.Entities;

namespace ECommerceApp.Domain.Interfaces;

public interface ICartRepository : IGenericRepository<Cart>
{
    Task<Cart> GetActiveCartByUserIdAsync(Guid userId);
    Task<Cart> GetCartWithItemsAsync(Guid cartId);
    Task<List<Cart>> GetUserCartsHistoryAsync(Guid userId);
}
