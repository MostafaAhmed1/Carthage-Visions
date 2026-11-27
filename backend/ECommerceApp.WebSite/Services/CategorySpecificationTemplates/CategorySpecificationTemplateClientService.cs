using ECommerceApp.Application.Dtos;
using System.Text.Json;
using System.Text;

namespace ECommerceApp.WebSite.Services.CategorySpecificationTemplates
{
    public class CategorySpecificationTemplateClientService : BaseClientService, ICategorySpecificationTemplateClientService
    {
        public CategorySpecificationTemplateClientService
            (HttpClient httpClient, JsonSerializerOptions serializerOptions) : base(httpClient, serializerOptions)
        {
        }

        public async Task<IEnumerable<CategorySpecificationTemplateDto>> GetByCategoryIdAsync(Guid categoryId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"api/categoryspecificationtemplates/category/{categoryId}");
                response.EnsureSuccessStatusCode();
                
                var json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<IEnumerable<CategorySpecificationTemplateDto>>(json, _jsonOptions) 
                       ?? new List<CategorySpecificationTemplateDto>();
            }
            catch (HttpRequestException ex)
            {
                throw new InvalidOperationException($"Error retrieving specification templates for category {categoryId}: {ex.Message}", ex);
            }
        }

        public async Task<CategorySpecificationTemplateDto?> GetByIdAsync(Guid id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"api/categoryspecificationtemplates/{id}");
                
                if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                    return null;
                    
                response.EnsureSuccessStatusCode();
                
                var json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<CategorySpecificationTemplateDto>(json, _jsonOptions);
            }
            catch (HttpRequestException ex)
            {
                throw new InvalidOperationException($"Error retrieving specification template {id}: {ex.Message}", ex);
            }
        }

        public async Task<CategorySpecificationTemplateDto> CreateAsync(CreateCategorySpecificationTemplateDto dto)
        {
            try
            {
                var json = JsonSerializer.Serialize(dto, _jsonOptions);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                
                var response = await _httpClient.PostAsync("api/categoryspecificationtemplates", content);
                response.EnsureSuccessStatusCode();
                
                var responseJson = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<CategorySpecificationTemplateDto>(responseJson, _jsonOptions)
                       ?? throw new InvalidOperationException("Failed to deserialize created template");
            }
            catch (HttpRequestException ex)
            {
                throw new InvalidOperationException($"Error creating specification template: {ex.Message}", ex);
            }
        }

        public async Task<CategorySpecificationTemplateDto> UpdateAsync(Guid id, UpdateCategorySpecificationTemplateDto dto)
        {
            try
            {
                var json = JsonSerializer.Serialize(dto, _jsonOptions);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                
                var response = await _httpClient.PutAsync($"api/categoryspecificationtemplates/{id}", content);
                response.EnsureSuccessStatusCode();
                
                var responseJson = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<CategorySpecificationTemplateDto>(responseJson, _jsonOptions)
                       ?? throw new InvalidOperationException("Failed to deserialize updated template");
            }
            catch (HttpRequestException ex)
            {
                throw new InvalidOperationException($"Error updating specification template {id}: {ex.Message}", ex);
            }
        }

        public async Task DeleteAsync(Guid id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"api/categoryspecificationtemplates/{id}");
                response.EnsureSuccessStatusCode();
            }
            catch (HttpRequestException ex)
            {
                throw new InvalidOperationException($"Error deleting specification template {id}: {ex.Message}", ex);
            }
        }

        public async Task ReorderAsync(Guid categoryId, List<Guid> templateIds)
        {
            try
            {
                var json = JsonSerializer.Serialize(templateIds, _jsonOptions);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                
                var response = await _httpClient.PostAsync($"api/categoryspecificationtemplates/category/{categoryId}/reorder", content);
                response.EnsureSuccessStatusCode();
            }
            catch (HttpRequestException ex)
            {
                throw new InvalidOperationException($"Error reordering specification templates for category {categoryId}: {ex.Message}", ex);
            }
        }
    }
}