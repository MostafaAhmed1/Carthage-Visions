using ECommerceApp.Application.Common;
using ECommerceApp.Application.Dtos;
using ECommerceApp.Application.Dtos.Common;
using Microsoft.AspNetCore.Components.Forms;

namespace ECommerceApp.WebSite.Services.Products;

public interface IProductClientService
{
    Task<Result<ProductDto>> GetByIdAsync(Guid id);
    Task<Result<PaginatedList<ProductDto>>> GetAllAsync(int pageIndex = 1, int pageSize = 10);
    Task<Result<PaginatedList<ProductDto>>> GetByCategoryAsync(Guid categoryId, int pageIndex = 1, int pageSize = 10);
    Task<Result<PaginatedList<ProductDto>>> SearchAsync(string searchTerm, int pageIndex = 1, int pageSize = 10);
    Task<Result<ProductDto>> CreateAsync(ProductDto productDto, List<CreateImageDto> images, List<CreateVideoDto> videos, List<string> youTubeUrls, List<CreateProductSpecificationDto> specifications = null);
    Task<Result<ProductDto>> UpdateAsync(Guid id, string name, string description, decimal basePrice, int stockQuantity, decimal? discountedPrice, bool isAvailable, Guid categoryId, List<CreateImageDto> newImages, List<Guid> removedImageIds, List<CreateVideoDto> newVideos, List<string> newYouTubeUrls, List<Guid> removedVideoIds, List<CreateProductSpecificationDto> specifications = null);
    Task<Result<bool>> DeleteAsync(Guid id);
    Task<Result<PaginatedList<ProductDto>>> GetByFiltersAsync(
        decimal? minPrice = null,
        decimal? maxPrice = null,
        bool? inStock = null,
        bool? hasDiscount = null,
        List<Guid>? categoryIds = null,
        string? sortBy = null,
        bool ascending = true,
        int pageIndex = 1,
        int pageSize = 10);
}