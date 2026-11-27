using ECommerceApp.Domain.Entities;

namespace ECommerceApp.Domain.Interfaces;

public interface IDiscountRepository : IGenericRepository<Discount>
{
    Task<Discount?> GetByCodeAsync(string code);
    Task<bool> IsValidDiscountAsync(Discount discount, decimal orderTotal);
}