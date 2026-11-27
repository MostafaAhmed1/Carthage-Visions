using ECommerceApp.Domain.Entities;

namespace ECommerceApp.Domain.Interfaces;

public interface ICategorySpecificationTemplateRepository : IGenericRepository<CategorySpecificationTemplate>
{
    Task<IReadOnlyList<CategorySpecificationTemplate>> GetByCategoryIdAsync(Guid categoryId);
    Task<IReadOnlyList<CategorySpecificationTemplate>> GetByCategoryIdOrderedAsync(Guid categoryId);
    Task<CategorySpecificationTemplate?> GetByNameAndCategoryAsync(string name, Guid categoryId);
    Task<bool> ExistsByNameAndCategoryAsync(string name, Guid categoryId, Guid? excludeId = null);
    Task<int> GetMaxDisplayOrderByCategoryAsync(Guid categoryId);
}