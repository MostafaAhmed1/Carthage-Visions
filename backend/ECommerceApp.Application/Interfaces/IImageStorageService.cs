namespace ECommerceApp.Application.Interfaces
{
    public interface IImageStorageService
    {
        Task<string> SaveImageAsync(byte[] fileContent, string fileName);
        Task DeleteImageAsync(string filePath);
    }
}