using ECommerceApp.Domain.Entities;
using ECommerceApp.Domain.Interfaces;
using ECommerceApp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ECommerceApp.Infrastructure.Repositories;

public class ProductRepository : GenericRepository<Product>, IProductRepository
{
    public ProductRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyList<Product>> GetProductsByCategoryAsync(Guid categoryId)
    {
        return await _dbSet.Where(p => p.CategoryId == categoryId)
                          .Include(p => p.Category)
                          .ToListAsync();
    }

    public async Task<IReadOnlyList<Product>> GetProductsByNameAsync(string searchTerm)
    {
        return await _dbSet.Where(p => p.Name.ToLower().Contains(searchTerm.ToLower()))
                          .Include(p => p.Category)
                          .Include(p => p.Images)
                          .Include(p => p.Videos)
                          .Include(p => p.Specifications)
                          .ToListAsync();
    }

    public async Task<IReadOnlyList<Product>> GetProductsByFiltersAsync(
        decimal? minPrice,
        decimal? maxPrice,
        bool? inStock,
        bool? hasDiscount,
        List<Guid>? categoryIds,
        string? sortBy,
        bool ascending)
    {
        var query = _dbSet.AsQueryable();

        if (minPrice.HasValue)
            query = query.Where(p => p.BasePrice >= minPrice.Value);

        if (maxPrice.HasValue)
            query = query.Where(p => p.BasePrice <= maxPrice.Value);

        if (inStock.HasValue)
            query = query.Where(p => inStock.Value ? p.StockQuantity > 0 : p.StockQuantity == 0);

        if (hasDiscount.HasValue)
            query = query.Where(p => hasDiscount.Value ? p.DiscountedPrice.HasValue : !p.DiscountedPrice.HasValue);

        if (categoryIds != null && categoryIds.Any())
            query = query.Where(p => categoryIds.Contains(p.CategoryId.HasValue? (Guid)p.CategoryId.Value : Guid.Empty));

        query = sortBy?.ToLower() switch
        {
            "price" => ascending ? query.OrderBy(p => p.BasePrice) : query.OrderByDescending(p => p.BasePrice),
            "name" => ascending ? query.OrderBy(p => p.Name) : query.OrderByDescending(p => p.Name),
            "created" => ascending ? query.OrderBy(p => p.CreatedAt) : query.OrderByDescending(p => p.CreatedAt),
            _ => query.OrderByDescending(p => p.CreatedAt)
        };

        return await query.Include(p => p.Category)
                         .Include(p => p.Images)
                         .Include(p => p.Videos)
                         .ToListAsync();
    }

    public async Task<List<Product>> GetAllWithDetailsAsync()
    {
        return await _dbSet.Include(p => p.Category)
                          .Include(p => p.Images)
                          .Include(p => p.Videos)
                          .Include(p => p.Specifications)
                          .ToListAsync();
    }

    public async Task<Product> GetProductWithDetailsAsync(Guid id)
    {
        return await _dbSet.Include(p => p.Category)
                          .Include(p => p.Images)
                          .Include(p => p.Videos)
                          .Include(p => p.Specifications)
                          .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<int> GetProductCountByCategoryAsync(Guid categoryId)
    {
        return await _dbSet.CountAsync(p => p.CategoryId == categoryId);
    }

    public async Task<IReadOnlyList<Product>> GetProductsByPriceRangeAsync(decimal minPrice, decimal maxPrice)
    {
        return await _dbSet.Where(p => p.BasePrice >= minPrice && p.BasePrice <= maxPrice)
                          .Include(p => p.Category)
                          .ToListAsync();
    }

    public async Task<Product> GetProductWithCategoryAsync(Guid id)
    {
        return await _dbSet.Include(p => p.Category)
                         .FirstOrDefaultAsync(p => p.Id == id);
    }
}