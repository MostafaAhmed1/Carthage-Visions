using ECommerceApp.Infrastructure.ImageProcessing.Interfaces;
using Microsoft.Extensions.Configuration;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.Formats.Webp;
using SixLabors.ImageSharp.Processing;

namespace ECommerceApp.Infrastructure.ImageProcessing
{
    public class ImageResizer : IImageResizer
    {
        private readonly int _maxWidth;
        private readonly int _maxHeight;
        private readonly int _quality;
        private readonly string _outputFormat;

        public ImageResizer(IConfiguration configuration)
        {
            var section = configuration.GetSection("ImageProcessing");
            _maxWidth = section.GetValue<int>("MaxWidth");
            _maxHeight = section.GetValue<int>("MaxHeight");
            _quality = section.GetValue<int>("Quality");
            _outputFormat = section.GetValue<string>("OutputFormat") ?? "WebP";
        }

        public async Task<byte[]> ResizeImageAsync(Stream inputImage, int width, int height)
        {
            using var image = await Image.LoadAsync(inputImage);
            image.Mutate(x => x.Resize(width, height));

            using var output = new MemoryStream();
            await SaveWithFormatAsync(image, output);
            return output.ToArray();
        }

        public async Task<byte[]> ResizeImageAsync(Stream inputImage)
        {
            IImageFormat format = await Image.DetectFormatAsync(inputImage);
            inputImage.Position = 0;

            using var image = await Image.LoadAsync(inputImage);

            var ratioX = (double)_maxWidth / image.Width;
            var ratioY = (double)_maxHeight / image.Height;
            var ratio = Math.Min(ratioX, ratioY);

            var newWidth = (int)(image.Width * ratio);
            var newHeight = (int)(image.Height * ratio);

            image.Mutate(x => x.Resize(newWidth, newHeight));

            using var outputStream = new MemoryStream();
            await SaveWithFormatAsync(image, outputStream);
            return outputStream.ToArray();
        }

        private async Task SaveWithFormatAsync(Image image, Stream stream)
        {
            if (_outputFormat.Equals("WebP", StringComparison.OrdinalIgnoreCase))
            {
                var webpEncoder = new WebpEncoder
                {
                    Quality = _quality
                };
                await image.SaveAsWebpAsync(stream, webpEncoder);
            }
            else
            {
                var jpegEncoder = new JpegEncoder
                {
                    Quality = _quality
                };
                await image.SaveAsJpegAsync(stream, jpegEncoder);
            }
        }
    }
}
