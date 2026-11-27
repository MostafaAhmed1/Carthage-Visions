using ECommerceApp.Domain.Entities;
using System;
using System.Threading.Tasks;

namespace ECommerceApp.Domain.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IUserRepository Users { get; }
    IProductRepository Products { get; }
    ICategoryRepository Categories { get; }
    IOrderRepository Orders { get; }
    IWishlistRepository Wishlists { get; }
    ICartRepository Carts { get; }    
    IDiscountRepository Discounts { get; }
    IGenericRepository<Payment> Payments { get; }
    IGenericRepository<Image> Images { get; }
    IGenericRepository<Video> Videos { get; }
    IDirectTransferRepository DirectTransfers { get; }
    IGenericRepository<DirectTransferWallet> DirectTransferWallets { get; }
    IPasswordResetTokenRepository PasswordResetTokens { get; }
    ICategorySpecificationTemplateRepository CategorySpecificationTemplates { get; }

    bool AddLog(string text, string notes = "");
    Task<int> SaveChangesAsync();
}