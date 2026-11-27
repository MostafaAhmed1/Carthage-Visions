using ECommerceApp.Domain.Entities;

namespace ECommerceApp.Domain.Interfaces;

public interface IUserRepository : IGenericRepository<User>
{
    Task<User> CheckExistanceEmailOrPhone(string Email, string phone);
    Task<User> GetUserByEmailAsync(string email);
    Task<User> GetUserByPhoneAsync(string phone);
    Task<User> GetUserWithOrdersAsync(Guid id);
    Task<User> GetUserWithWishlistAsync(Guid id);
    Task<User> GetUserWithAddressesAsync(Guid id);
    
    // Refresh Token operations
    Task<User> GetUserByRefreshTokenAsync(string refreshToken);
    Task AddRefreshTokenAsync(RefreshToken refreshToken);
    Task<RefreshToken> GetRefreshTokenAsync(string token);
    Task<IEnumerable<RefreshToken>> GetUserRefreshTokensAsync(Guid userId);
    Task RevokeRefreshTokenAsync(string token);
}