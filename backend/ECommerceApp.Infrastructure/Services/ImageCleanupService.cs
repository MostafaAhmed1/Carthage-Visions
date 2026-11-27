using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using ECommerceApp.Application.Interfaces;
using ECommerceApp.Domain.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace ECommerceApp.Infrastructure.Services
{
    public class ImageCleanupService : IImageCleanupService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IImageStorageService _imageStorageService;
        private readonly ILogger<ImageCleanupService> _logger;
        private readonly string _uploadDirectory;

        public ImageCleanupService(
            IUnitOfWork unitOfWork,
            IImageStorageService imageStorageService,
            ILogger<ImageCleanupService> logger,
            IConfiguration configuration)
        {
            _unitOfWork = unitOfWork;
            _imageStorageService = imageStorageService;
            _logger = logger;
            _uploadDirectory = configuration["ImageStorage:UploadDirectory"] 
                ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
        }

        public async Task<List<string>> GetOrphanedImagesAsync()
        {
            try
            {
                // الحصول على جميع الصور المرتبطة في قاعدة البيانات
                var dbImages = await _unitOfWork.Images.GetAllAsync();
                var dbImageFileNames = dbImages.Select(img => Path.GetFileName(img.Url)).ToHashSet();

                // الحصول على جميع الملفات في مجلد الرفع
                if (!Directory.Exists(_uploadDirectory))
                {
                    return new List<string>();
                }

                var physicalFiles = Directory.GetFiles(_uploadDirectory)
                    .Select(Path.GetFileName)
                    .Where(fileName => !string.IsNullOrEmpty(fileName))
                    .ToList();

                // العثور على الصور غير المرتبطة
                var orphanedImages = physicalFiles
                    .Where(fileName => !dbImageFileNames.Contains(fileName))
                    .ToList();

                _logger.LogInformation($"Found {orphanedImages.Count} orphaned images out of {physicalFiles.Count} total files");
                
                return orphanedImages;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting orphaned images");
                throw new ApplicationException($"Error getting orphaned images: {ex.Message}", ex);
            }
        }

        public async Task<int> CleanupOrphanedImagesAsync()
        {
            try
            {
                var orphanedImages = await GetOrphanedImagesAsync();
                int deletedCount = 0;

                foreach (var fileName in orphanedImages)
                {
                    try
                    {
                        var filePath = Path.Combine(_uploadDirectory, fileName);
                        if (File.Exists(filePath))
                        {
                            await Task.Run(() => File.Delete(filePath));
                            deletedCount++;
                            _logger.LogInformation($"Deleted orphaned image: {fileName}");
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, $"Failed to delete orphaned image: {fileName}");
                    }
                }

                _logger.LogInformation($"Cleanup completed. Deleted {deletedCount} orphaned images");
                return deletedCount;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred during image cleanup");
                throw new ApplicationException($"Error during image cleanup: {ex.Message}", ex);
            }
        }
    }
}