using ECommerceApp.Domain.Entities;

namespace ECommerceApp.Domain.Interfaces
{
    public interface IPasswordResetTokenRepository : IGenericRepository<PasswordResetToken>
    {
        Task<PasswordResetToken?> GetByTokenAsync(string token);
        Task<PasswordResetToken?> GetByResetCodeAsync(string email, string resetCode);
        Task<IEnumerable<PasswordResetToken>> GetActiveTokensByUserIdAsync(Guid userId);
        Task RevokeAllUserTokensAsync(Guid userId);
        Task<bool> IsResetCodeValidAsync(string email, string resetCode);
        Task CleanupExpiredTokensAsync();
    }
}