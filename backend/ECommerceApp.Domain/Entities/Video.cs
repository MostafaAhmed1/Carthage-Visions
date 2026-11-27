namespace ECommerceApp.Domain.Entities;

public class Video : EntityBase
{
    public string? FileName { get; set; }
    public string? Url { get; set; }
    public string? ExternalUrl { get; set; }
    public VideoType Type { get; set; } = VideoType.Local;
    public string? AltText { get; set; }
    
    // Navigation properties
    public Guid ProductId { get; set; }
    public Product Product { get; set; }
}

public enum VideoType
{
    Local = 0,
    YouTube = 1
}
