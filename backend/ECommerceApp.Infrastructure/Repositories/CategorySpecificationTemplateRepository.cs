using ECommerceApp.Domain.Entities;
using ECommerceApp.Domain.Interfaces;
using ECommerceApp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ECommerceApp.Infrastructure.Repositories;

public class CategorySpecificationTemplateRepository : GenericRepository<CategorySpecificationTemplate>, ICategorySpecificationTemplateRepository
{
    public CategorySpecificationTemplateRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyList<CategorySpecificationTemplate>> GetByCategoryIdAsync(Guid categoryId)
    {
        return await _context.CategorySpecificationTemplates
            .Where(t => t.CategoryId == categoryId)
            .Include(t => t.Category)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<CategorySpecificationTemplate>> GetByCategoryIdOrderedAsync(Guid categoryId)
    {
        return await _context.CategorySpecificationTemplates
            .Where(t => t.CategoryId == categoryId)
            .Include(t => t.Category)
            .OrderBy(t => t.DisplayOrder)
            .ThenBy(t => t.Name)
            .ToListAsync();
    }

    public async Task<CategorySpecificationTemplate?> GetByNameAndCategoryAsync(string name, Guid categoryId)
    {
        return await _context.CategorySpecificationTemplates
            .FirstOrDefaultAsync(t => t.Name == name && t.CategoryId == categoryId);
    }

    public async Task<bool> ExistsByNameAndCategoryAsync(string name, Guid categoryId, Guid? excludeId = null)
    {
        var query = _context.CategorySpecificationTemplates
            .Where(t => t.Name == name && t.CategoryId == categoryId);

        if (excludeId.HasValue)
        {
            query = query.Where(t => t.Id != excludeId.Value);
        }

        return await query.AnyAsync();
    }

    public async Task<int> GetMaxDisplayOrderByCategoryAsync(Guid categoryId)
    {
        var maxOrder = await _context.CategorySpecificationTemplates
            .Where(t => t.CategoryId == categoryId)
            .MaxAsync(t => (int?)t.DisplayOrder);

        return maxOrder ?? 0;
    }
}