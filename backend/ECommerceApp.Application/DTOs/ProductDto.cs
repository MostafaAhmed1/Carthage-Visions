using ECommerceApp.Application.Dtos.Common;

namespace ECommerceApp.Application.Dtos;

public class ProductDto : BaseDto
{
    public string Name { get; set; }
    public string? NameAr { get; set; }
    public string? NameEn { get; set; }
    public string? DescriptionAr { get; set; }
    public string? DescriptionEn { get; set; }
    public string Slug { get; set; } = string.Empty;
    public string CategorySlug { get; set; } = string.Empty;
    public string? Description { get; set; } = string.Empty;
    public decimal BasePrice { get; set; }
    public decimal? DiscountedPrice { get; set; }
    public int StockQuantity { get; set; }
    public bool IsAvailable { get; set; }
    public List<string> ImageUrls { get; set; }
    public Guid CategoryId { get; set; }
    public string CategoryName { get; set; }
    public string? CategoryNameAr { get; set; }
    public string? CategoryNameEn { get; set; }
    public List<ImageDto> Images { get; set; } = new List<ImageDto>();
    public List<VideoDto> Videos { get; set; } = new List<VideoDto>();
    public List<ProductSpecificationDto> Specifications { get; set; } = new List<ProductSpecificationDto>();
}

public class CreateProductDto
{
    public string Name { get; set; }
    public string? NameAr { get; set; }
    public string? NameEn { get; set; }
    public string? DescriptionAr { get; set; }
    public string? DescriptionEn { get; set; }
    public string? Slug { get; set; }
    public string? Description { get; set; } = string.Empty;
    public decimal BasePrice { get; set; }
    public int StockQuantity { get; set; }
    public Guid CategoryId { get; set; }
    public List<CreateImageDto> Images { get; set; }
    public List<CreateVideoDto> Videos { get; set; }
    public List<string> YouTubeVideoUrls { get; set; }
    public List<CreateProductSpecificationDto> Specifications { get; set; } = new List<CreateProductSpecificationDto>();
}

public class UpdateProductDto
{
    public Guid Id { get; set; }
    public Guid CategoryId { get; set; }
    public string Name { get; set; }
    public string? NameAr { get; set; }
    public string? NameEn { get; set; }
    public string? DescriptionAr { get; set; }
    public string? DescriptionEn { get; set; }
    public string? Slug { get; set; }
    public string? Description { get; set; } = string.Empty;
    public decimal BasePrice { get; set; }
    public int StockQuantity { get; set; }
    public decimal? DiscountedPrice { get; set; }
    public bool IsAvailable { get; set; }
    public List<CreateImageDto> NewImages { get; set; }
    public List<Guid> RemovedImageIds { get; set; }
    public List<CreateVideoDto> NewVideos { get; set; }
    public List<string> NewYouTubeVideoUrls { get; set; }
    public List<Guid> RemovedVideoIds { get; set; }
    public List<UpdateProductSpecificationDto> Specifications { get; set; } = new List<UpdateProductSpecificationDto>();
    public List<Guid> RemovedSpecificationIds { get; set; } = new List<Guid>();
}