namespace ECommerceApp.Domain.Entities;

public class CategorySpecificationTemplate : EntityBase
{
    public string Name { get; set; } = string.Empty;
    public string? Unit { get; set; }
    public bool IsRequired { get; set; }
    public int DisplayOrder { get; set; }
    public Guid CategoryId { get; set; }
    
    // Navigation properties
    public Category Category { get; set; } = null!;
}