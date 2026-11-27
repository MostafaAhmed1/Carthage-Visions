namespace ECommerceApp.WebSite.Services.ImageCleanup
{
    public interface IImageCleanupClientService
    {
        Task<OrphanedImagesResponse> GetOrphanedImagesAsync();
        Task<CleanupResponse> CleanupOrphanedImagesAsync();
        Task<StorageInfoResponse> GetStorageInfoAsync();
    }

    public class OrphanedImagesResponse
    {
        public int Count { get; set; }
        public List<string> Images { get; set; } = new();
    }

    public class CleanupResponse
    {
        public string Message { get; set; } = string.Empty;
        public int DeletedCount { get; set; }
    }

    public class StorageInfoResponse
    {
        public int TotalFiles { get; set; }
        public int OrphanedFiles { get; set; }
        public double TotalSizeMB { get; set; }
        public double OrphanedSizeMB { get; set; }
        public double PotentialSavingsMB { get; set; }
    }
}