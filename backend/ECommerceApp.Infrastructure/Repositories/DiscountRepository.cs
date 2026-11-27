using ECommerceApp.Domain.Entities;
using ECommerceApp.Domain.Interfaces;
using ECommerceApp.Infrastructure.Data;

namespace ECommerceApp.Infrastructure.Repositories;

public class DiscountRepository : GenericRepository<Discount>, IDiscountRepository
{
    private readonly ApplicationDbContext _context;
    public DiscountRepository(ApplicationDbContext context) : base(context)
    {
        _context = context;
    }

    public Task<Discount?> GetByCodeAsync(string code)
    {
        throw new NotImplementedException();
    }

    public Task<bool> IsValidDiscountAsync(Discount discount, decimal orderTotal)
    {
        throw new NotImplementedException();
    }
}