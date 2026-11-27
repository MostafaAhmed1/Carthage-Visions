using ECommerceApp.Domain.Entities;
using ECommerceApp.Domain.Enums;
using ECommerceApp.Domain.Interfaces;
using ECommerceApp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ECommerceApp.Infrastructure.Repositories
{
    internal class DirectTransferRepository : GenericRepository<DirectTransferProof>, IDirectTransferRepository
    {
        public DirectTransferRepository(ApplicationDbContext context) : base(context)
        {
        }

        public Task<bool> ExistsByOrderIdAsync(Guid orderId)
        {
            return _context
                .DirectTransfer
                .AnyAsync(p => p.OrderId == orderId);
        }

        public Task<List<DirectTransferProof?>> GetPendingProofsAsync()
        {
            return _context
                .DirectTransfer
                .Include(p => p.Wallet)
                .Include(p => p.Order)
                .Include(p => p.User)
                .Where(p => p.Status == PaymentStatus.Pending)
                .Cast<DirectTransferProof?>()
                .ToListAsync();
        }

        public Task<DirectTransferProof?> GetProofByOrderIdAsync(Guid orderId)
        {
            return _context
                .DirectTransfer
                .Include(p => p.Wallet)
                .Include(p => p.Order)
                .Include(p => p.User)
                .FirstOrDefaultAsync(p => p.OrderId == orderId);
        }
    }
}