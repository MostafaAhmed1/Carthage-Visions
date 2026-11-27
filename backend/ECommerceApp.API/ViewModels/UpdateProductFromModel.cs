namespace ECommerceApp.API.ViewModels
{
    public class UpdateProductFromModel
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
        public List<IFormFile>? NewImages { get; set; }
        public List<Guid>? RemovedImageIds { get; set; }
        public List<IFormFile>? NewVideos { get; set; }
        public List<string>? NewYouTubeVideoUrls { get; set; }
        public List<Guid>? RemovedVideoIds { get; set; }
        public List<CreateProductSpecificationFromModel>? Specifications { get; set; }
    }
}
