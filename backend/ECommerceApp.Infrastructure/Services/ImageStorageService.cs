using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using ECommerceApp.Application.Interfaces;
using Microsoft.Extensions.Configuration;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;

namespace ECommerceApp.Infrastructure.Services
{
    public class ImageStorageService : IImageStorageService
    {
        private readonly string _uploadDirectory;

        public ImageStorageService(IConfiguration configuration)
        {
            _uploadDirectory = configuration["ImageStorage:UploadDirectory"]
                ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");

            // Ensure upload directory exists
            if (!Directory.Exists(_uploadDirectory))
            {
                Directory.CreateDirectory(_uploadDirectory);
            }
        }

        public async Task<string> SaveImageAsync(byte[] fileContent, string fileName)
        {
            if (fileContent == null || fileContent.Length < 256)
            {
                throw new ApplicationException("Image file is empty or invalid.");
            }

            // Decode before writing: reject blank/transparent files and use the
            // detected format for the stored extension so the MIME type matches
            // the bytes the browser actually receives.
            using var input = new MemoryStream(fileContent);
            IImageFormat? format = await Image.DetectFormatAsync(input);
            if (format == null)
            {
                throw new ApplicationException("Unsupported image format.");
            }

            input.Position = 0;
            using var image = await Image.LoadAsync<Rgba32>(input);
            if (image.Width < 64 || image.Height < 64)
            {
                throw new ApplicationException("Image is too small to display as a product photo.");
            }

            using var sample = image.Clone(x => x.Resize(64, 64));
            if (!HasVisiblePixels(sample))
            {
                throw new ApplicationException("Image has no visible pixels.");
            }

            var extension = NormalizeExtension(format);
            var uniqueFileName = $"{Guid.NewGuid():N}_{SafeBaseName(fileName)}.{extension}";
            var filePath = Path.Combine(_uploadDirectory, uniqueFileName);

            await File.WriteAllBytesAsync(filePath, fileContent);

            // Return the relative path that can be used in URLs
            return Path.Combine("uploads", uniqueFileName).Replace("\\", "/");
        }

        public async Task DeleteImageAsync(string filePath)
        {
            try
            {
                // Convert URL path to file system path
                var fullPath = Path.Combine(_uploadDirectory,
                    Path.GetFileName(filePath.Replace("/", "\\"))
                );

                if (File.Exists(fullPath))
                {
                    await Task.Run(() => File.Delete(fullPath));
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"Error deleting image: {ex.Message}", ex);
            }
        }

        private static bool HasVisiblePixels(Image<Rgba32> image)
        {
            for (var y = 0; y < image.Height; y++)
            {
                for (var x = 0; x < image.Width; x++)
                {
                    if (image[x, y].A > 16) return true;
                }
            }

            return false;
        }

        private static string NormalizeExtension(IImageFormat format)
        {
            var extension = format.FileExtensions?.FirstOrDefault()?.ToLowerInvariant();
            return extension switch
            {
                "jpg" or "jpeg" => "jpg",
                "png" => "png",
                "gif" => "gif",
                "webp" => "webp",
                "bmp" => "bmp",
                _ => throw new ApplicationException("Unsupported image format.")
            };
        }

        private static string SafeBaseName(string? fileName)
        {
            var name = Path.GetFileNameWithoutExtension(fileName ?? "image");
            var safe = new string(name.Where(c => char.IsLetterOrDigit(c) || c == '-' || c == '_').Take(40).ToArray());
            return string.IsNullOrWhiteSpace(safe) ? "image" : safe;
        }
    }
}
