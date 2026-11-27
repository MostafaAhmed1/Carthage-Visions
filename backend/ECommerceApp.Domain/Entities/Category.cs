namespace ECommerceApp.Domain.Entities;

public class Category : EntityBase
{
    public string Name { get; set; }
    public string? NameAr { get; set; }
    public string? NameEn { get; set; }
    public string? DescriptionAr { get; set; }
    public string? DescriptionEn { get; set; }
    public string? Slug { get; set; }
    public string Description { get; set; }
    public int? ImageId { get; set; }
    public Image? Image { get; set; }
    public Guid? ParentCategoryId { get; set; }
    public Category? ParentCategory { get; set; }
    public List<Category>? SubCategories { get; set; }
    public List<Product>? Products { get; set; }
    public List<CategorySpecificationTemplate>? SpecificationTemplates { get; set; }
}