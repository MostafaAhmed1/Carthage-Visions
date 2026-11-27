namespace ECommerceApp.API.ViewModels
{
    public class CreateProductFromModel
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
        public List<IFormFile>? Images { get; set; }
        public List<IFormFile>? Videos { get; set; }
        public List<string>? YouTubeVideoUrls { get; set; }
        public List<CreateProductSpecificationFromModel>? Specifications { get; set; }
    }

    public class CreateProductSpecificationFromModel
    {
        public string Name { get; set; }
        public string? Value { get; set; }
        public string? Unit { get; set; }
        public int DisplayOrder { get; set; }
    }
}
