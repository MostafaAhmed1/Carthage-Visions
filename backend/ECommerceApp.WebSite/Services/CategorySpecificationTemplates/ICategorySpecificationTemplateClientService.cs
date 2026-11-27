using ECommerceApp.Application.Dtos;

namespace ECommerceApp.WebSite.Services.CategorySpecificationTemplates
{
    public interface ICategorySpecificationTemplateClientService
    {
        Task<IEnumerable<CategorySpecificationTemplateDto>> GetByCategoryIdAsync(Guid categoryId);
        Task<CategorySpecificationTemplateDto?> GetByIdAsync(Guid id);
        Task<CategorySpecificationTemplateDto> CreateAsync(CreateCategorySpecificationTemplateDto dto);
        Task<CategorySpecificationTemplateDto> UpdateAsync(Guid id, UpdateCategorySpecificationTemplateDto dto);
        Task DeleteAsync(Guid id);
        Task ReorderAsync(Guid categoryId, List<Guid> templateIds);
    }
}