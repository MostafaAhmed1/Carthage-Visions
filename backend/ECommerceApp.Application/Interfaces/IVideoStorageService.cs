using System.Threading.Tasks;

namespace ECommerceApp.Application.Interfaces;

public interface IVideoStorageService
{
    Task<string> SaveVideoAsync(byte[] fileContent, string fileName);
    Task DeleteVideoAsync(string filePath);
}
