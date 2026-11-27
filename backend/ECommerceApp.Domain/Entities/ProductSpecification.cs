namespace ECommerceApp.Domain.Entities;

public class ProductSpecification : EntityBase
{
    public string Name { get; set; } = string.Empty;
    public string? Value { get; set; } = string.Empty;
    public string? Unit { get; set; }
    public int DisplayOrder { get; set; }
    public Guid ProductId { get; set; }
    
    public Product Product { get; set; } = null!;
}