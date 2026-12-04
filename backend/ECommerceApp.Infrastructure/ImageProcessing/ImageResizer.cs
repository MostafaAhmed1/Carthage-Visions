using ECommerceApp.Infrastructure.ImageProcessing.Interfaces;
using Microsoft.Extensions.Configuration;
using SkiaSharp;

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

        public Task<byte[]> ResizeImageAsync(Stream inputImage, int width, int height)
        {
            if (inputImage == null) throw new ArgumentNullException(nameof(inputImage));
            if (width <= 0) throw new ArgumentOutOfRangeException(nameof(width));
            if (height <= 0) throw new ArgumentOutOfRangeException(nameof(height));

            return Task.Run(() => ResizeAndEncode(inputImage, width, height));
        }

        public Task<byte[]> ResizeImageAsync(Stream inputImage)
        {
            if (inputImage == null) throw new ArgumentNullException(nameof(inputImage));
            return Task.Run(() => ResizeAndEncode(inputImage, null, null));
        }

        private byte[] ResizeAndEncode(Stream inputImage, int? width, int? height)
        {
            if (inputImage.CanSeek)
            {
                inputImage.Position = 0;
            }

            using var source = SKBitmap.Decode(inputImage)
                ?? throw new ApplicationException("Unsupported image format.");
            if (source.Width == 0 || source.Height == 0)
            {
                throw new ApplicationException("Unsupported image format.");
            }

            int targetWidth;
            int targetHeight;
            if (width.HasValue && height.HasValue)
            {
                targetWidth = width.Value;
                targetHeight = height.Value;
            }
            else
            {
                var ratioX = (double)_maxWidth / source.Width;
                var ratioY = (double)_maxHeight / source.Height;
                var ratio = Math.Min(ratioX, ratioY);

                targetWidth = Math.Max(1, (int)(source.Width * ratio));
                targetHeight = Math.Max(1, (int)(source.Height * ratio));
            }

            if (targetWidth == source.Width && targetHeight == source.Height)
            {
                return Encode(source);
            }

            using var resized = source.Resize(
                new SKImageInfo(targetWidth, targetHeight),
                new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.None))
                ?? throw new ApplicationException("Image resize failed.");

            return Encode(resized);
        }

        private byte[] Encode(SKBitmap bitmap)
        {
            var isWebp = _outputFormat.Equals("WebP", StringComparison.OrdinalIgnoreCase);
            if (!isWebp && bitmap.AlphaType != SKAlphaType.Opaque)
            {
                // JPEG has no alpha channel; flatten transparent photos onto
                // white instead of the black background raw conversion produces.
                using var flattened = new SKBitmap(bitmap.Width, bitmap.Height, SKColorType.Rgba8888, SKAlphaType.Premul);
                using (var canvas = new SKCanvas(flattened))
                {
                    canvas.Clear(SKColors.White);
                    canvas.DrawBitmap(bitmap, 0, 0);
                    canvas.Flush();
                }

                return EncodeBitmap(flattened, SKEncodedImageFormat.Jpeg);
            }

            return EncodeBitmap(bitmap, isWebp ? SKEncodedImageFormat.Webp : SKEncodedImageFormat.Jpeg);
        }

        private byte[] EncodeBitmap(SKBitmap bitmap, SKEncodedImageFormat format)
        {
            using var image = SKImage.FromBitmap(bitmap);
            using var data = image.Encode(format, _quality)
                ?? throw new ApplicationException("Image encoding failed.");
            using var output = new MemoryStream();
            data.SaveTo(output);
            return output.ToArray();
        }
    }
}
