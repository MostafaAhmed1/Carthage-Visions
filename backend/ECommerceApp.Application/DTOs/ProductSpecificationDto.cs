using ECommerceApp.Application.Dtos.Common;

namespace ECommerceApp.Application.Dtos;

public class ProductSpecificationDto : BaseDto
{
    public string Name { get; set; } = string.Empty;
    public string? NameAr { get; set; }
    public string? NameEn { get; set; }
    public string? Value { get; set; }
    public string? ValueAr { get; set; }
    public string? ValueEn { get; set; }
    public string? Unit { get; set; }
    public string? UnitAr { get; set; }
    public string? UnitEn { get; set; }
    public int DisplayOrder { get; set; }
    public Guid ProductId { get; set; }
}

public class CreateProductSpecificationDto
{
    public string Name { get; set; } = string.Empty;
    public string? Value { get; set; }
    public string? Unit { get; set; }
    public int DisplayOrder { get; set; }
}

public class UpdateProductSpecificationDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Value { get; set; }
    public string? Unit { get; set; }
    public int DisplayOrder { get; set; }
}