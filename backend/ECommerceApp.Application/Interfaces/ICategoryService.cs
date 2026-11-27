using ECommerceApp.Application.Common;
using ECommerceApp.Application.Dtos;

namespace ECommerceApp.Application.Interfaces;

public interface ICategoryService
{
    Task<Result<CategoryDto>> GetByIdAsync(Guid id);
    Task<Result<CategoryDto>> GetBySlugAsync(string slug);
    Task<Result<IEnumerable<CategoryDto>>> GetAllAsync();
    Task<Result<IEnumerable<CategoryDto>>> GetAllWithImagesAsync();
    Task<Result<IEnumerable<CategoryDto>>> GetMainCategoriesAsync();
    Task<Result<IEnumerable<CategoryDto>>> GetSubCategoriesAsync(Guid parentId);
    Task<Result<CategoryDto>> CreateAsync(CreateCategoryDto createCategoryDto);
    Task<Result<CategoryDto>> UpdateAsync(UpdateCategoryDto categoryDto);
    Task<Result<bool>> DeleteAsync(Guid id);
    
    Task<Result<IEnumerable<CategoryDto>>> GetCategoryTreeAsync();
    Task<Result<IEnumerable<CategoryDto>>> GetPopularCategoriesAsync(int count = 5);
    Task<Result<CategoryDto>> GetCategoryWithProductsAsync(Guid id, int pageIndex = 1, int pageSize = 10);
    Task<Result<IEnumerable<CategoryDto>>> GetRelatedCategoriesAsync(Guid categoryId, int count = 5);
}