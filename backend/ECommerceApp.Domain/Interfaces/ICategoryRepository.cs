using ECommerceApp.Domain.Entities;

namespace ECommerceApp.Domain.Interfaces;
public interface ICategoryRepository : IGenericRepository<Category>
{
    Task<Category> GetByIdWithImageAsync(Guid id);
    Task<IReadOnlyList<Category>> GetMainCategoriesAsync();
    Task<IReadOnlyList<Category>> GetSubCategoriesAsync(Guid parentId);
    Task<Category> GetCategoryWithProductsAsync(Guid id);
    Task<Category> GetCategoryWithSubCategoriesAsync(Guid id);
    Task<IReadOnlyList<Category>> GetCategoriesWithImagesAsync();
    
    // New methods
    Task<IReadOnlyList<Category>> GetCategoriesWithProductCountAsync();
    Task<Category> GetCategoryWithFullDetailsAsync(Guid id);
    Task<IReadOnlyList<Category>> GetRelatedCategoriesAsync(Guid categoryId, int count);
    Task<IReadOnlyList<Category>> GetCategoryPathAsync(Guid categoryId);
}