using ECommerceApp.Application.Dtos.Common;

namespace ECommerceApp.Application.Dtos
{
    public class ImageDto : BaseDto
    {
        public string FileName { get; set; }
        public string FilePath { get; set; }
    }

    public class CreateImageDto
    {
        public string FileName { get; set; }
        public byte[] FileContent { get; set; }
        public string? ContentType { get; set; }
        public string AltText { get => FileName; }
    }
}