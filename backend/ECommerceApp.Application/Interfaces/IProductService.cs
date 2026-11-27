using ECommerceApp.Application.Dtos;
using ECommerceApp.Application.Dtos.Common;

namespace ECommerceApp.Application.Interfaces;

public interface IProductService
{
    Task<ProductDto> GetByIdAsync(Guid id);
    Task<ProductDto> GetBySlugAsync(string slug);
    Task<PaginatedList<ProductDto>> GetAllAsync(int pageIndex = 1, int pageSize = 10);
    Task<PaginatedList<ProductDto>> GetByCategoryAsync(Guid categoryId, int pageIndex = 1, int pageSize = 10);
    Task<PaginatedList<ProductDto>> SearchAsync(string searchTerm, int pageIndex = 1, int pageSize = 10);
    Task<PaginatedList<ProductDto>> GetByFiltersAsync(
        decimal? minPrice = null,
        decimal? maxPrice = null,
        bool? inStock = null,
        bool? hasDiscount = null,
        List<Guid>? categoryIds = null,
        string? sortBy = null,
        bool ascending = true,
        int pageIndex = 1,
        int pageSize = 10
    );
    Task<ProductDto> CreateAsync(CreateProductDto createProductDto);
    Task<ProductDto> UpdateAsync(UpdateProductDto updateProductDto);
    Task DeleteAsync(Guid id);
}