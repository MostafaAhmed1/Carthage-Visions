using ECommerceApp.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceApp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // يتطلب تسجيل الدخول
    public class ImageCleanupController : ControllerBase
    {
        private readonly IImageCleanupService _imageCleanupService;
        private readonly ILogger<ImageCleanupController> _logger;

        public ImageCleanupController(
            IImageCleanupService imageCleanupService,
            ILogger<ImageCleanupController> logger)
        {
            _imageCleanupService = imageCleanupService;
            _logger = logger;
        }

        /// <summary>
        /// الحصول على قائمة بالصور غير المرتبطة بأي منتج
        /// </summary>
        /// <returns>قائمة بأسماء الملفات غير المرتبطة</returns>
        [HttpGet("orphaned-images")]
        public async Task<ActionResult<List<string>>> GetOrphanedImages()
        {
            try
            {
                var orphanedImages = await _imageCleanupService.GetOrphanedImagesAsync();
                return Ok(new
                {
                    Count = orphanedImages.Count,
                    Images = orphanedImages
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting orphaned images");
                return StatusCode(500, new { Message = "حدث خطأ أثناء الحصول على الصور غير المرتبطة" });
            }
        }

        /// <summary>
        /// حذف جميع الصور غير المرتبطة بأي منتج
        /// </summary>
        /// <returns>عدد الصور المحذوفة</returns>
        [HttpDelete("cleanup")]
        public async Task<ActionResult> CleanupOrphanedImages()
        {
            try
            {
                var deletedCount = await _imageCleanupService.CleanupOrphanedImagesAsync();
                return Ok(new
                {
                    Message = $"تم حذف {deletedCount} صورة غير مرتبطة بنجاح",
                    DeletedCount = deletedCount
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during image cleanup");
                return StatusCode(500, new { Message = "حدث خطأ أثناء تنظيف الصور" });
            }
        }

        /// <summary>
        /// الحصول على إحصائيات استخدام المساحة
        /// </summary>
        /// <returns>معلومات حول استخدام المساحة</returns>
        [HttpGet("storage-info")]
        public async Task<ActionResult> GetStorageInfo()
        {
            try
            {
                var orphanedImages = await _imageCleanupService.GetOrphanedImagesAsync();
                
                // حساب حجم الملفات
                var uploadDirectory = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
                long totalSize = 0;
                long orphanedSize = 0;
                int totalFiles = 0;

                if (Directory.Exists(uploadDirectory))
                {
                    var allFiles = Directory.GetFiles(uploadDirectory);
                    totalFiles = allFiles.Length;
                    
                    foreach (var file in allFiles)
                    {
                        var fileInfo = new FileInfo(file);
                        totalSize += fileInfo.Length;
                        
                        if (orphanedImages.Contains(Path.GetFileName(file)))
                        {
                            orphanedSize += fileInfo.Length;
                        }
                    }
                }

                return Ok(new
                {
                    TotalFiles = totalFiles,
                    OrphanedFiles = orphanedImages.Count,
                    TotalSizeMB = Math.Round(totalSize / (1024.0 * 1024.0), 2),
                    OrphanedSizeMB = Math.Round(orphanedSize / (1024.0 * 1024.0), 2),
                    PotentialSavingsMB = Math.Round(orphanedSize / (1024.0 * 1024.0), 2)
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting storage info");
                return StatusCode(500, new { Message = "حدث خطأ أثناء الحصول على معلومات التخزين" });
            }
        }
    }
}