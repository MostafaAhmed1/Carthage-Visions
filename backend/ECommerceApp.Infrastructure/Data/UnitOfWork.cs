using ECommerceApp.Domain.Entities;
using ECommerceApp.Domain.Interfaces;
using ECommerceApp.Infrastructure.Data;
using ECommerceApp.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;


namespace ECommerceApp.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;
    private IUserRepository _userRepository;
    private IProductRepository _productRepository;
    private ICategoryRepository _categoryRepository;
    private IOrderRepository _orderRepository;
    private IWishlistRepository _wishlistRepository;
    private ICartRepository _cartRepository;
    private IGenericRepository<Payment> _paymentRepository;
    private IGenericRepository<Image> _imageRepository;
    private IGenericRepository<Video> _videoRepository;
    private IDiscountRepository _discountRepository;
    private IDirectTransferRepository _directTransferRepository;
    private IGenericRepository<DirectTransferWallet> _directTransferWalletRepository;
    private IPasswordResetTokenRepository _passwordResetTokenRepository;
    private ICategorySpecificationTemplateRepository _categorySpecificationTemplateRepository;

    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;
    }

    public bool AddLog(string text, string notes = "")
    {        
        if (_context.Database.ExecuteSql($"insert into tbllogs (text, notes) values ({text},{notes})") > 0)
        {
            return true;
        }

        // Log insertion failed
        return false;
    }

    public IUserRepository Users => _userRepository ??= new UserRepository(_context);
    public IProductRepository Products => _productRepository ??= new ProductRepository(_context);
    public ICategoryRepository Categories => _categoryRepository ??= new CategoryRepository(_context);
    public IOrderRepository Orders => _orderRepository ??= new OrderRepository(_context);
    public IWishlistRepository Wishlists => _wishlistRepository ??= new WishlistRepository(_context);
    public ICartRepository Carts => _cartRepository ??= new CartRepository(_context);
    public IGenericRepository<Payment> Payments => _paymentRepository ??= new GenericRepository<Payment>(_context);
    public IGenericRepository<Image> Images => _imageRepository??= new GenericRepository<Image>(_context);
    public IGenericRepository<Video> Videos => _videoRepository ??= new GenericRepository<Video>(_context);
    public IDiscountRepository Discounts => _discountRepository ??= new DiscountRepository(_context);
    public IDirectTransferRepository DirectTransfers => _directTransferRepository ??= new DirectTransferRepository(_context);
    public IGenericRepository<DirectTransferWallet> DirectTransferWallets => 
        _directTransferWalletRepository ??= new GenericRepository<DirectTransferWallet>(_context);
    public IPasswordResetTokenRepository PasswordResetTokens => _passwordResetTokenRepository ??= new PasswordResetTokenRepository(_context);
    public ICategorySpecificationTemplateRepository CategorySpecificationTemplates => _categorySpecificationTemplateRepository ??= new CategorySpecificationTemplateRepository(_context);

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public void Dispose()
    {
        _context.Dispose();
    }

}