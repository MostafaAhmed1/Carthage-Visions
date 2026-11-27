using ECommerceApp.Application.Common;
using ECommerceApp.Application.Dtos;
using ECommerceApp.Application.Interfaces;
using ECommerceApp.Domain.Entities;
using ECommerceApp.Domain.Interfaces;

namespace ECommerceApp.Application.Services;

public class CategoryService : ICategoryService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IImageStorageService _imageStorageService;

    public CategoryService(IUnitOfWork unitOfWork, IImageStorageService imageStorageService)
    {
        _unitOfWork = unitOfWork;
        _imageStorageService = imageStorageService;
    }

    public async Task<Result<CategoryDto>> GetByIdAsync(Guid id)
    {
        try
        {
            var category = await _unitOfWork.Categories.GetCategoryWithSubCategoriesAsync(id);
            if (category == null)
                return Result<CategoryDto>.FailureResult("الفئة غير موجودة");

            return Result<CategoryDto>.SuccessResult(MapToDto(category), "تم العثور على الفئة بنجاح");
        }
        catch (Exception ex)
        {
            return Result<CategoryDto>.FailureResult($"خطأ في استرجاع الفئة: {ex.Message}");
        }
    }

    public async Task<Result<CategoryDto>> GetBySlugAsync(string slug)
    {
        try
        {
            var normalized = SlugHelper.Slugify(slug);
            var categories = await _unitOfWork.Categories.GetAllAsync();
            var match = categories.FirstOrDefault(c =>
                SlugHelper.Slugify(c.Slug) == normalized ||
                SlugHelper.Slugify(c.NameEn) == normalized ||
                SlugHelper.Slugify(c.Name) == normalized ||
                string.Equals($"category-{c.Id:N}", normalized, StringComparison.OrdinalIgnoreCase));

            if (match == null)
                return Result<CategoryDto>.FailureResult("الفئة غير موجودة");

            var category = await _unitOfWork.Categories.GetCategoryWithSubCategoriesAsync(match.Id) ?? match;
            return Result<CategoryDto>.SuccessResult(MapToDto(category), "تم العثور على الفئة بنجاح");
        }
        catch (Exception ex)
        {
            return Result<CategoryDto>.FailureResult($"خطأ في استرجاع الفئة: {ex.Message}");
        }
    }

    public async Task<Result<IEnumerable<CategoryDto>>> GetAllAsync()
    {
        try
        {
            var categories = await _unitOfWork.Categories.GetAllAsync();
            var categoryDtos = categories.Select(MapToDto);
            return Result<IEnumerable<CategoryDto>>.SuccessResult(categoryDtos, "تم استرجاع جميع الفئات بنجاح");
        }
        catch (Exception ex)
        {
            return Result<IEnumerable<CategoryDto>>.FailureResult($"خطأ في استرجاع الفئات: {ex.Message}");
        }
    }

    public async Task<Result<IEnumerable<CategoryDto>>> GetAllWithImagesAsync()
    {
        try
        {
            var categories = await _unitOfWork.Categories.GetCategoriesWithImagesAsync();
            var categoryDtos = categories.Select(MapToDto);
            return Result<IEnumerable<CategoryDto>>.SuccessResult(categoryDtos, "تم استرجاع جميع الفئات بنجاح");
        }
        catch (Exception ex)
        {
            return Result<IEnumerable<CategoryDto>>.FailureResult($"خطأ في استرجاع الفئات: {ex.Message}");
        }
    }

    public async Task<Result<IEnumerable<CategoryDto>>> GetMainCategoriesAsync()
    {
        try
        {
            var categories = await _unitOfWork.Categories.GetMainCategoriesAsync();
            var categoryDtos = categories.Select(MapToDto);
            return Result<IEnumerable<CategoryDto>>.SuccessResult(categoryDtos, "تم استرجاع الفئات الرئيسية بنجاح");
        }
        catch (Exception ex)
        {
            return Result<IEnumerable<CategoryDto>>.FailureResult($"خطأ في استرجاع الفئات الرئيسية: {ex.Message}");
        }
    }

    public async Task<Result<IEnumerable<CategoryDto>>> GetSubCategoriesAsync(Guid parentId)
    {
        try
        {
            var parentCategory = await _unitOfWork.Categories.GetByIdAsync(parentId);
            if (parentCategory == null)
                return Result<IEnumerable<CategoryDto>>.FailureResult("الفئة الأساسية غير موجودة");

            var subCategories = await _unitOfWork.Categories.GetSubCategoriesAsync(parentId);
            var categoryDtos = subCategories.Select(MapToDto);
            return Result<IEnumerable<CategoryDto>>.SuccessResult(categoryDtos, "تم استرجاع الفئات الفرعية بنجاح");
        }
        catch (Exception ex)
        {
            return Result<IEnumerable<CategoryDto>>.FailureResult($"خطأ في استرجاع الفئات الفرعية: {ex.Message}");
        }
    }

    public async Task<Result<CategoryDto>> CreateAsync(CreateCategoryDto createCategoryDto)
    {
        try
        {
            if (createCategoryDto == null)
                return Result<CategoryDto>.FailureResult("بيانات الفئة مطلوبة");

            if (string.IsNullOrWhiteSpace(createCategoryDto.Name))
                return Result<CategoryDto>.FailureResult("اسم الفئة مطلوب");

            // إزالة التحقق من وجود الصورة كشرط إجباري
            var category = new Category
            {
                Name = createCategoryDto.Name,
                NameAr = createCategoryDto.NameAr,
                NameEn = createCategoryDto.NameEn,
                DescriptionAr = createCategoryDto.DescriptionAr,
                DescriptionEn = createCategoryDto.DescriptionEn,
                Slug = SlugHelper.Slugify(createCategoryDto.Slug ?? createCategoryDto.NameEn ?? createCategoryDto.Name),
                Description = createCategoryDto.Description,
                ParentCategoryId = createCategoryDto.ParentCategoryId,
                CreatedAt = DateTime.UtcNow
            };

            // جعل الصورة اختيارية
            if (createCategoryDto.Image != null && createCategoryDto.Image.FileContent != null && createCategoryDto.Image.FileContent.Length > 0)
            {
                var imagePath = await _imageStorageService.SaveImageAsync(createCategoryDto.Image.FileContent, createCategoryDto.Image.FileName);
                category.Image = new Image
                {
                    Url = imagePath,
                    FileName = createCategoryDto.Image.FileName,
                    IsDefault = true,
                    AltText = createCategoryDto.Image.AltText,                    
                };
            }

            await _unitOfWork.Categories.AddAsync(category);
            await _unitOfWork.SaveChangesAsync();

            return Result<CategoryDto>.SuccessResult(MapToDto(category), "تم إنشاء الفئة بنجاح");
        }
        catch (Exception ex)
        {
            return Result<CategoryDto>.FailureResult($"خطأ في إنشاء الفئة: {ex.Message}");
        }
    }

    public async Task<Result<CategoryDto>> UpdateAsync(UpdateCategoryDto categoryDto)
    {
        try
        {
            if (categoryDto == null)
                return Result<CategoryDto>.FailureResult("بيانات التحديث مطلوبة");

            if (string.IsNullOrWhiteSpace(categoryDto.Name))
                return Result<CategoryDto>.FailureResult("اسم الفئة مطلوب");

            var category = await _unitOfWork.Categories.GetByIdWithImageAsync(categoryDto.Id);
            if (category == null)
                return Result<CategoryDto>.FailureResult("الفئة غير موجودة");

            category.Name = categoryDto.Name;
            category.NameAr = categoryDto.NameAr;
            category.NameEn = categoryDto.NameEn;
            category.DescriptionAr = categoryDto.DescriptionAr;
            category.DescriptionEn = categoryDto.DescriptionEn;
            category.Slug = SlugHelper.Slugify(categoryDto.Slug ?? categoryDto.NameEn ?? categoryDto.Name);
            category.Description = categoryDto.Description;
            category.ParentCategoryId = categoryDto.ParentCategoryId;
            category.UpdatedAt = DateTime.UtcNow;

            // Handle image update
            if (categoryDto.NewImage != null)
            {
                if (category.Image != null)
                {
                    await _imageStorageService.DeleteImageAsync(category.Image.Url);
                    await _unitOfWork.Images.DeleteAsync(category.Image);
                }

                var imagePath = await _imageStorageService.SaveImageAsync(categoryDto.NewImage.FileContent, categoryDto.NewImage.FileName);
                category.Image = new Image
                {
                    Url = imagePath,
                    FileName = categoryDto.NewImage.FileName,
                    IsDefault = true,
                    AltText = categoryDto.NewImage.AltText,
                };
            }

            await _unitOfWork.SaveChangesAsync();
            return Result<CategoryDto>.SuccessResult(MapToDto(category), "تم تحديث الفئة بنجاح");
        }
        catch (Exception ex)
        {
            return Result<CategoryDto>.FailureResult($"خطأ في تحديث الفئة: {ex.Message}");
        }
    }

    public async Task<Result<bool>> DeleteAsync(Guid id)
    {
        try
        {
            var category = await _unitOfWork.Categories.GetCategoryWithFullDetailsAsync(id);
            if (category == null)
                return Result<bool>.FailureResult("الفئة غير موجودة");

            // Check if category has subcategories
            if (category.SubCategories.Any())
                return Result<bool>.FailureResult("لا يمكن حذف الفئة لأنها تحتوي على فئات فرعية");

            // Delete associated image
            if (category.Image != null)
            {
                await _imageStorageService.DeleteImageAsync(category.Image.Url);
                await _unitOfWork.Images.DeleteAsync(category.Image);
            }

            await _unitOfWork.Categories.DeleteAsync(category);
            await _unitOfWork.SaveChangesAsync();

            return Result<bool>.SuccessResult(true, "تم حذف الفئة بنجاح");
        }
        catch (Exception ex)
        {
            return Result<bool>.FailureResult($"خطأ في حذف الفئة: {ex.Message}");
        }
    }
    
    public async Task<Result<IEnumerable<CategoryDto>>> GetCategoryTreeAsync()
    {
        try
        {
            var mainCategories = await GetMainCategoriesAsync();
            if (!mainCategories.Success)
                return Result<IEnumerable<CategoryDto>>.FailureResult(mainCategories.Message);

            var categoryList = mainCategories.Data.ToList();
            foreach (var category in categoryList)
            {
                await LoadSubCategoriesRecursivelyAsync(category);
            }
            
            return Result<IEnumerable<CategoryDto>>.SuccessResult(categoryList, "تم استرجاع شجرة الفئات بنجاح");
        }
        catch (Exception ex)
        {
            return Result<IEnumerable<CategoryDto>>.FailureResult($"خطأ في استرجاع شجرة الفئات: {ex.Message}");
        }
    }

    public async Task<Result<IEnumerable<CategoryDto>>> GetPopularCategoriesAsync(int count = 10)
    {
        try
        {
            var categories = await _unitOfWork.Categories.GetCategoriesWithProductCountAsync();
            var popularCategories = categories
                .OrderByDescending(c => c.Products?.Count)
                .Take(count)
                .Select(MapToDto);

            return Result<IEnumerable<CategoryDto>>.SuccessResult(popularCategories, "تم استرجاع الفئات الشائعة بنجاح");
        }
        catch (Exception ex)
        {
            return Result<IEnumerable<CategoryDto>>.FailureResult($"خطأ في استرجاع الفئات الشائعة: {ex.Message}");
        }
    }

    public async Task<Result<CategoryDto>> GetCategoryWithProductsAsync(Guid id, int pageIndex = 1, int pageSize = 10)
    {
        try
        {
            var category = await _unitOfWork.Categories.GetCategoryWithProductsAsync(id);
            if (category == null)
                return Result<CategoryDto>.FailureResult("الفئة غير موجودة");

            var dto = MapToDto(category);
            var productDtos = category.Products
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .Select(p => new ProductDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    NameAr = p.NameAr ?? p.Name,
                    NameEn = p.NameEn ?? p.Name,
                    DescriptionAr = p.DescriptionAr ?? p.Description,
                    DescriptionEn = p.DescriptionEn ?? p.Description,
                    Slug = SlugHelper.Resolve(p.NameEn, p.Name, p.Id, "product"),
                    CategorySlug = SlugHelper.Resolve(category.NameEn, category.Name, category.Id, "category"),
                    Description = p.Description,
                    BasePrice = p.BasePrice,
                    DiscountedPrice = p.DiscountedPrice,
                    StockQuantity = p.StockQuantity,
                    IsAvailable = p.IsAvailable,
                    CategoryId = p.CategoryId.HasValue ? (Guid)p.CategoryId.Value : Guid.Empty,
                    CategoryName = category.Name,
                    CategoryNameAr = category.NameAr ?? category.Name,
                    CategoryNameEn = category.NameEn ?? category.Name,
                    Images = p.Images?.Select(i => new ImageDto { Id = i.Id, FilePath = i.Url }).ToList()
                })
                .ToList();

            return Result<CategoryDto>.SuccessResult(dto, "تم استرجاع الفئة مع المنتجات بنجاح");
        }
        catch (Exception ex)
        {
            return Result<CategoryDto>.FailureResult($"خطأ في استرجاع الفئة مع المنتجات: {ex.Message}");
        }
    }

    public async Task<Result<IEnumerable<CategoryDto>>> GetRelatedCategoriesAsync(Guid categoryId, int count = 5)
    {
        try
        {
            var category = await _unitOfWork.Categories.GetByIdAsync(categoryId);
            if (category == null)
                return Result<IEnumerable<CategoryDto>>.FailureResult("الفئة غير موجودة");

            // Get categories with same parent or sibling categories
            var relatedCategories = new List<Category>();
            
            if (category.ParentCategoryId.HasValue)
            {
                var siblings = await _unitOfWork.Categories.GetSubCategoriesAsync(category.ParentCategoryId.Value);
                relatedCategories.AddRange(siblings.Where(c => c.Id != categoryId).Take(count));
            }
            else
            {
                var mainCategories = await _unitOfWork.Categories.GetMainCategoriesAsync();
                relatedCategories.AddRange(mainCategories.Where(c => c.Id != categoryId).Take(count));
            }

            var relatedDtos = relatedCategories.Select(MapToDto);
            return Result<IEnumerable<CategoryDto>>.SuccessResult(relatedDtos, "تم استرجاع الفئات ذات الصلة بنجاح");
        }
        catch (Exception ex)
        {
            return Result<IEnumerable<CategoryDto>>.FailureResult($"خطأ في استرجاع الفئات ذات الصلة: {ex.Message}");
        }
    }

    private async Task LoadSubCategoriesRecursivelyAsync(CategoryDto categoryDto)
    {
        var subCategoriesResult = await GetSubCategoriesAsync(categoryDto.Id);
        if (subCategoriesResult.Success)
        {
            categoryDto.SubCategories = subCategoriesResult.Data.ToList();

            foreach (var subCategory in categoryDto.SubCategories)
            {
                await LoadSubCategoriesRecursivelyAsync(subCategory);
            }
        }
    }
    
    private CategoryDto MapToDto(Category category)
    { 
        var dto = new CategoryDto
        {
            Id = category.Id,
            Name = category.Name,
            NameAr = category.NameAr ?? category.Name,
            NameEn = category.NameEn ?? category.Name,
            DescriptionAr = category.DescriptionAr ?? category.Description,
            DescriptionEn = category.DescriptionEn ?? category.Description,
            Slug = SlugHelper.Resolve(category.NameEn, category.Name, category.Id, "category"),
            Description = category.Description,
            ParentCategoryId = category.ParentCategoryId,
            ParentCategoryName = category.ParentCategory?.Name,
            SubCategories = category.SubCategories?.Select(MapToDto).ToList(),
            CreatedAt = category.CreatedAt,
            UpdatedAt = category.UpdatedAt,
        };

        // Assuming Image is optional, so we check for null
        dto.Image = category.Image != null ? new ImageDto
        {
            FileName = category.Image.FileName,
            FilePath = category.Image.Url,
        } : null;

        if (category.Products != null)
        {
            dto.Products = category.Products?.Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                NameAr = p.NameAr ?? p.Name,
                NameEn = p.NameEn ?? p.Name,
                Description = p.Description,
                DescriptionAr = p.DescriptionAr ?? p.Description,
                DescriptionEn = p.DescriptionEn ?? p.Description,
                Slug = SlugHelper.Resolve(p.NameEn, p.Name, p.Id, "product"),
                CategorySlug = SlugHelper.Resolve(category.NameEn, category.Name, category.Id, "category"),
                BasePrice = p.BasePrice,
                DiscountedPrice = p.DiscountedPrice,
                StockQuantity = p.StockQuantity,
                IsAvailable = p.IsAvailable,
                CategoryId = p.CategoryId.HasValue ? (Guid)p.CategoryId.Value : Guid.Empty,
                CategoryName = category.Name,
                CategoryNameAr = category.NameAr ?? category.Name,
                CategoryNameEn = category.NameEn ?? category.Name,
                Images = p.Images?.Select(i => new ImageDto { Id = i.Id, FilePath = i.Url }).ToList(),
                ImageUrls = p.Images?.Select(i => i.Url).ToList()
            }).ToList();
        }
        else
        {
            dto.Products = new List<ProductDto>();
        }

        return dto;
    }

}