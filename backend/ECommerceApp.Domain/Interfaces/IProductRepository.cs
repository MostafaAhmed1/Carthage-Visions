using ECommerceApp.Domain.Entities;

namespace ECommerceApp.Domain.Interfaces;

public interface IProductRepository : IGenericRepository<Product>
{
    Task<IReadOnlyList<Product>> GetProductsByCategoryAsync(Guid categoryId);
    Task<IReadOnlyList<Product>> GetProductsByNameAsync(string searchTerm);
    Task<IReadOnlyList<Product>> GetProductsByPriceRangeAsync(decimal minPrice, decimal maxPrice);
    Task<Product> GetProductWithCategoryAsync(Guid id);
    
    // New methods
    Task<IReadOnlyList<Product>> GetProductsByFiltersAsync(
        decimal? minPrice,
        decimal? maxPrice,
        bool? inStock,
        bool? hasDiscount,
        List<Guid>? categoryIds,
        string? sortBy,
        bool ascending);
    Task<List<Product>> GetAllWithDetailsAsync();
    Task<Product> GetProductWithDetailsAsync(Guid id);
    Task<int> GetProductCountByCategoryAsync(Guid categoryId);
}