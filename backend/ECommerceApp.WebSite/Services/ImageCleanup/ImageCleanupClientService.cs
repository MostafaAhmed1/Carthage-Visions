using ECommerceApp.WebSite.Helpers;
using System.Net.Http.Json;
using System.Text.Json;

namespace ECommerceApp.WebSite.Services.ImageCleanup
{
    public class ImageCleanupClientService : BaseClientService, IImageCleanupClientService
    {
        private readonly ILogger<ImageCleanupClientService> _logger;

        public ImageCleanupClientService(HttpClient httpClient, JsonSerializerOptions jsonOptions, ILogger<ImageCleanupClientService> logger)
         : base(httpClient, jsonOptions)
        {
            _logger = logger;
        }

        public async Task<OrphanedImagesResponse> GetOrphanedImagesAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{ApiRoutes.BaseUrl}api/ImageCleanup/orphaned-images");
                
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    var result = JsonSerializer.Deserialize<OrphanedImagesResponse>(content, _jsonOptions);
                    return result ?? new OrphanedImagesResponse();
                }
                else
                {
                    _logger.LogError($"Failed to get orphaned images. Status: {response.StatusCode}");
                    return new OrphanedImagesResponse();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting orphaned images");
                return new OrphanedImagesResponse();
            }
        }

        public async Task<CleanupResponse> CleanupOrphanedImagesAsync()
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"{ApiRoutes.BaseUrl}api/ImageCleanup/cleanup");
                
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    var result = JsonSerializer.Deserialize<CleanupResponse>(content, _jsonOptions);
                    return result ?? new CleanupResponse { Message = "تم التنظيف بنجاح" };
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError($"Failed to cleanup images. Status: {response.StatusCode}, Content: {errorContent}");
                    return new CleanupResponse { Message = "فشل في تنظيف الصور" };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred during image cleanup");
                return new CleanupResponse { Message = "حدث خطأ أثناء تنظيف الصور" };
            }
        }

        public async Task<StorageInfoResponse> GetStorageInfoAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{ApiRoutes.BaseUrl}api/ImageCleanup/storage-info");
                
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    var result = JsonSerializer.Deserialize<StorageInfoResponse>(content, _jsonOptions);
                    return result ?? new StorageInfoResponse();
                }
                else
                {
                    _logger.LogError($"Failed to get storage info. Status: {response.StatusCode}");
                    return new StorageInfoResponse();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting storage info");
                return new StorageInfoResponse();
            }
        }
    }
}