using ECommerceApp.Domain.Entities;
using ECommerceApp.Domain.Interfaces;
using ECommerceApp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ECommerceApp.Infrastructure.Repositories
{
    public class UserRepository : GenericRepository<User>, IUserRepository
    {
        public UserRepository(ApplicationDbContext context) : base(context)
        {
        }

        public Task<User> CheckExistanceEmailOrPhone(string email, string phone)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(phone))
            {
                return null;
            }

            email = email.ToLower();
            phone = phone.ToLower();

            return _context.Users
                .Include(u => u.Addresses)
                .FirstOrDefaultAsync(u => u.Email.ToLower() == email || u.PhoneNumber.ToLower() == phone);
        }

        public async Task<User> GetUserByEmailAsync(string email)
        {
            if (string.IsNullOrEmpty(email))
            {
                return null;
            }

            return await _context.Users
                .Include(u => u.Addresses)
                .FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<User> GetUserByPhoneAsync(string phone)
        {
            if (string.IsNullOrEmpty(phone))
            {
                return null;
            }

            return await _context.Users
                .Include(u => u.Addresses)
                .FirstOrDefaultAsync(u => u.PhoneNumber == phone);
        }

        public async Task<User> GetUserWithOrdersAsync(Guid id)
        {
            return await _context.Users
                .Include(u => u.Orders)
                    .ThenInclude(o => o.Items)
                .Include(u => u.Orders)
                    .ThenInclude(o => o.ShippingAddress)
                .FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<User> GetUserWithWishlistAsync(Guid id)
        {
            return await _context.Users
                .Include(u => u.Wishlist)
                    .ThenInclude(w => w.Items)
                        .ThenInclude(wi => wi.Product)
                .FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<User> GetUserWithAddressesAsync(Guid id)
        {
            return await _context.Users
                .Include(u => u.Addresses)
                .FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<User> GetUserByRefreshTokenAsync(string refreshToken)
        {
            return await _context.Users
                .Include(u => u.RefreshTokens)
                .FirstOrDefaultAsync(u => u.RefreshTokens.Any(rt => rt.Token == refreshToken));
        }

        public async Task AddRefreshTokenAsync(RefreshToken refreshToken)
        {
            await _context.RefreshTokens.AddAsync(refreshToken);
        }

        public async Task<RefreshToken> GetRefreshTokenAsync(string token)
        {
            return await _context.RefreshTokens
                .Include(rt => rt.User)
                .FirstOrDefaultAsync(rt => rt.Token == token);
        }

        public async Task<IEnumerable<RefreshToken>> GetUserRefreshTokensAsync(Guid userId)
        {
            return await _context.RefreshTokens
                .Where(rt => rt.UserId == userId)
                .ToListAsync();
        }

        public async Task RevokeRefreshTokenAsync(string token)
        {
            var refreshToken = await _context.RefreshTokens
                .FirstOrDefaultAsync(rt => rt.Token == token);

            if (refreshToken != null)
            {
                refreshToken.ExpiryDate = DateTime.UtcNow;
                _context.RefreshTokens.Update(refreshToken);
            }
        }

    }
}