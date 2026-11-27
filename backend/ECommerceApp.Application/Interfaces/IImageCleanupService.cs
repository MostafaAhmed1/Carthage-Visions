namespace ECommerceApp.Application.Interfaces
{
    public interface IImageCleanupService
    {
        Task<int> CleanupOrphanedImagesAsync();
        Task<List<string>> GetOrphanedImagesAsync();
    }
}