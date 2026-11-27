using ECommerceApp.Application.Dtos.Common;

namespace ECommerceApp.Application.Dtos;

public class CategoryDto : BaseDto
{
    public string Name { get; set; }
    public string? NameAr { get; set; }
    public string? NameEn { get; set; }
    public string? DescriptionAr { get; set; }
    public string? DescriptionEn { get; set; }
    public string Slug { get; set; } = string.Empty;
    public string Description { get; set; }
    public Guid? ParentCategoryId { get; set; }
    public string ParentCategoryName { get; set; }
    public List<CategoryDto> SubCategories { get; set; }
    public ImageDto Image { get; set; }
    public List<ProductDto> Products { get; set; }
}

public class CreateCategoryDto
{
    public string Name { get; set; }
    public string? NameAr { get; set; }
    public string? NameEn { get; set; }
    public string? DescriptionAr { get; set; }
    public string? DescriptionEn { get; set; }
    public string? Slug { get; set; }
    public string? Description { get; set; }
    public Guid? ParentCategoryId { get; set; }
    public CreateImageDto Image { get; set; }
}

public class UpdateCategoryDto : BaseDto
{
    public string Name { get; set; }
    public string? NameAr { get; set; }
    public string? NameEn { get; set; }
    public string? DescriptionAr { get; set; }
    public string? DescriptionEn { get; set; }
    public string? Slug { get; set; }
    public string Description { get; set; }
    public Guid? ParentCategoryId { get; set; }
    public CreateImageDto NewImage { get; set; }
}