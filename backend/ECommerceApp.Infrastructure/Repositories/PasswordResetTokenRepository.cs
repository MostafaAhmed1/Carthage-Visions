using ECommerceApp.Domain.Entities;
using ECommerceApp.Domain.Interfaces;
using ECommerceApp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ECommerceApp.Infrastructure.Repositories
{
    public class PasswordResetTokenRepository : GenericRepository<PasswordResetToken>, IPasswordResetTokenRepository
    {
        public PasswordResetTokenRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<PasswordResetToken?> GetByTokenAsync(string token)
        {
            return await _context.PasswordResetTokens
                .Include(p => p.User)
                .FirstOrDefaultAsync(p => p.Token == token 
                && !p.IsUsed && !p.IsRevoked && p.ExpiryDate > DateTime.UtcNow);
        }

        public async Task<PasswordResetToken?> GetByResetCodeAsync(string email, string resetCode)
        {
            return await _context.PasswordResetTokens
                .Include(p => p.User)
                .FirstOrDefaultAsync(p => p.User.Email == email && 
                                         p.ResetCode == resetCode &&
                                         !p.IsUsed && !p.IsRevoked && p.ExpiryDate > DateTime.UtcNow);
        }

        public async Task<IEnumerable<PasswordResetToken>> GetActiveTokensByUserIdAsync(Guid userId)
        {
            return await _context.PasswordResetTokens
                .Where(p => p.UserId == userId && p.IsActive)
                .ToListAsync();
        }

        public async Task RevokeAllUserTokensAsync(Guid userId)
        {
            var tokens = await _context.PasswordResetTokens
                .Where(p => p.UserId == userId && !p.IsUsed && !p.IsRevoked && p.ExpiryDate > DateTime.UtcNow)
                .ToListAsync();

            foreach (var token in tokens)
            {
                token.IsRevoked = true;
            }

            await _context.SaveChangesAsync();
        }

        public async Task<bool> IsResetCodeValidAsync(string email, string resetCode)
        {
            return await _context.PasswordResetTokens
                .AnyAsync(p => p.User.Email == email && 
                              p.ResetCode == resetCode && 
                              p.IsActive);
        }

        public async Task CleanupExpiredTokensAsync()
        {
            var expiredTokens = await _context.PasswordResetTokens
                .Where(p => p.ExpiryDate <= DateTime.UtcNow)
                .ToListAsync();

            _context.PasswordResetTokens.RemoveRange(expiredTokens);
            await _context.SaveChangesAsync();
        }
    }
}