namespace ECommerceApp.Domain.Entities
{
    public class Image : EntityBase
    {
        public string FileName { get; set; }
        public string Url { get; set; }
        public string? AltText { get; set; }
        public bool IsDefault { get; set; }

        // Navigation properties
        public Guid? ProductId { get; set; }
        public Product? Product { get; set; }
        
        public Guid? CategoryId { get; set; }
        public Category? Category { get; set; }
    }
}