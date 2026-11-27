using System;
using System.IO;
using System.Threading.Tasks;
using ECommerceApp.Application.Interfaces;
using Microsoft.Extensions.Configuration;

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
            try
            {
                // Generate unique file name to prevent conflicts
                var uniqueFileName = $"{Guid.NewGuid()}_{fileName}";
                var filePath = Path.Combine(_uploadDirectory, uniqueFileName);

                // Save the file
                await File.WriteAllBytesAsync(filePath, fileContent);

                // Return the relative path that can be used in URLs
                return Path.Combine("uploads", uniqueFileName).Replace("\\", "/");
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"Error saving image: {ex.Message}", ex);
            }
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
    }
}