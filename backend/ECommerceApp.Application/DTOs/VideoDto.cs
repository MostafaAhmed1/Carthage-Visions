using ECommerceApp.Application.Dtos.Common;
using ECommerceApp.Domain.Entities;

namespace ECommerceApp.Application.Dtos
{
    public class VideoDto : BaseDto
    {
        public string? FileName { get; set; }
        public string? FilePath { get; set; }
        public string? ExternalUrl { get; set; }
        public VideoType Type { get; set; }
    }

    public class CreateVideoDto
    {
        public string FileName { get; set; }
        public byte[] FileContent { get; set; }
        public string? ContentType { get; set; }
        public string AltText { get => FileName; }
    }

    public class CreateYouTubeVideoDto
    {
        public string Url { get; set; }
    }
}
