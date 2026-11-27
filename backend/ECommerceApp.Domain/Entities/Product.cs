namespace ECommerceApp.Domain.Entities;

public class Product : EntityBase
{
    public string Name { get; set; }
    public string? NameAr { get; set; }
    public string? NameEn { get; set; }
    public string? DescriptionAr { get; set; }
    public string? DescriptionEn { get; set; }
    public string? Slug { get; set; }
    public string? Description { get; set; }
    public decimal BasePrice { get; set; }
    public decimal? DiscountedPrice { get; set; }
    public int StockQuantity { get; set; }
    public bool IsAvailable { get; set; }
    public Guid? CategoryId { get; set; }
    
    public Category? Category { get; set; }
    public List<OrderItem> OrderItems { get; set; }
    public List<WishlistItem> WishlistItems { get; set; }
    public List<Image> Images { get; set; }
    public List<Video> Videos { get; set; }
    public List<ProductSpecification> Specifications { get; set; } = new();
    //public CartItem CartItem { get; set; }
}