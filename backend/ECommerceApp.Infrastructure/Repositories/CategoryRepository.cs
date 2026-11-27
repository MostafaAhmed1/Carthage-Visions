using ECommerceApp.Domain.Entities;
using ECommerceApp.Domain.Interfaces;
using ECommerceApp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ECommerceApp.Infrastructure.Repositories;

public class CategoryRepository : GenericRepository<Category>, ICategoryRepository
{
    public CategoryRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<Category> GetByIdWithImageAsync(Guid catId)
    {
        return await _dbSet.Where(c => c.Id == catId)
                          .Include(i => i.Image)
                          .FirstOrDefaultAsync();
    }

    public async Task<IReadOnlyList<Category>> GetMainCategoriesAsync()
    {
        return await _dbSet.Where(c => c.ParentCategoryId == null)
                          .Include(c => c.SubCategories)
                          .Include(i => i.Image)
                          .ToListAsync();
    }

    public async Task<IReadOnlyList<Category>> GetSubCategoriesAsync(Guid parentId)
    {
        return await _dbSet.Where(c => c.ParentCategoryId == parentId)
                          .Include(i => i.Image)
                          .ToListAsync();
    }

    public async Task<Category> GetCategoryWithProductsAsync(Guid id)
    {
        return await _dbSet
                          .Include(i => i.Image)
                          .Include(c => c.Products)
                          .ThenInclude(p => p.Images)
                          .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<Category> GetCategoryWithSubCategoriesAsync(Guid id)
    {
        return await _dbSet.Include(c => c.SubCategories)
            .Include(i => i.Image)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<IReadOnlyList<Category>> GetCategoriesWithProductCountAsync()
    {
        return await _dbSet.Include(i => i.Image)
            .Include(c => c.Products)
            .ThenInclude(p => p.Images)
            .ToListAsync();
    }

    public async Task<Category> GetCategoryWithFullDetailsAsync(Guid id)
    {
        return await _dbSet.Include(c => c.Products)
                          .Include(c => c.SubCategories)
                          .Include(c => c.ParentCategory)
                          .Include(c => c.Image)
                          .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<IReadOnlyList<Category>> GetCategoriesWithImagesAsync()
    {
        return await _dbSet.Include(c => c.Image)
                          .ToListAsync();
    }

    public async Task<IReadOnlyList<Category>> GetRelatedCategoriesAsync(Guid categoryId, int count)
    {
        var category = await GetByIdAsync(categoryId);
        if (category == null) return new List<Category>();

        return await _dbSet.Where(c => c.ParentCategoryId == category.ParentCategoryId && c.Id != categoryId)
                          .Take(count)
                          .ToListAsync();
    }

    public async Task<IReadOnlyList<Category>> GetCategoryPathAsync(Guid categoryId)
    {
        var path = new List<Category>();
        var current = await _dbSet.Include(c => c.ParentCategory)
                                .FirstOrDefaultAsync(c => c.Id == categoryId);

        while (current != null)
        {
            path.Add(current);
            current = current.ParentCategory;
        }

        path.Reverse();
        return path;
    }
}