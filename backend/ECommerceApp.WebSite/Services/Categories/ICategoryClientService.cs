using ECommerceApp.Application.Common;
using ECommerceApp.Application.Dtos;
using Microsoft.AspNetCore.Components.Forms;

namespace ECommerceApp.WebSite.Services.Categories;

public interface ICategoryClientService
{
    Task<Result<IEnumerable<CategoryDto>>> GetAllAsync();
    Task<Result<CategoryDto>> GetByIdAsync(Guid categoryId);
    Task<Result<IEnumerable<CategoryDto>>> GetMainCategoriesAsync();
    Task<Result<IEnumerable<CategoryDto>>> GetMainCategoriesWithProductsAsync(int count);
    Task<Result<IEnumerable<CategoryDto>>> GetSubCategoriesAsync(Guid parentId);
    Task<Result<CategoryDto>> CreateAsync(CreateCategoryDto category, CreateImageDto imageFile);
    Task<Result<CategoryDto>> UpdateAsync(Guid categoryId, CategoryDto category, CreateImageDto? imageFile = null);
    Task<Result<bool>> DeleteAsync(Guid categoryId);
}