using ECommerceApp.Application.Common;
using ECommerceApp.Application.Dtos;
using ECommerceApp.WebSite.Helpers;
using System.Text.Json;
using Microsoft.AspNetCore.Components.Forms;

namespace ECommerceApp.WebSite.Services.Categories;

public class CategoryClientService : BaseClientService, ICategoryClientService
{
    public CategoryClientService(HttpClient httpClient, JsonSerializerOptions jsonOptions) : base(httpClient, jsonOptions)
    {
    }

    public async Task<Result<IEnumerable<CategoryDto>>> GetAllAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync(ApiRoutes.Categories.GetAll);
            
            if (!response.IsSuccessStatusCode)
            {
                var errorText = await response.Content.ReadAsStringAsync();
                return Result<IEnumerable<CategoryDto>>.FailureResult($"Failed to get categories: {errorText}");
            }

            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<Result<IEnumerable<CategoryDto>>>(content, _jsonOptions);

            return result ?? Result<IEnumerable<CategoryDto>>.FailureResult("Failed to deserialize response.");
        }
        catch (Exception ex)
        {
            return Result<IEnumerable<CategoryDto>>.FailureResult($"Error getting categories: {ex.Message}");
        }
    }

    public async Task<Result<CategoryDto>> GetByIdAsync(Guid categoryId)
    {
        try
        {
            var response = await _httpClient.GetAsync(ApiRoutes.Categories.GetById.Replace("{id}", categoryId.ToString()));
            
            if (!response.IsSuccessStatusCode)
            {
                var errorText = await response.Content.ReadAsStringAsync();
                return Result<CategoryDto>.FailureResult($"Failed to get category: {errorText}");
            }

            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<Result<CategoryDto>>(content, _jsonOptions);

            return result ?? Result<CategoryDto>.FailureResult("Failed to deserialize response.");
        }
        catch (Exception ex)
        {
            return Result<CategoryDto>.FailureResult($"Error getting category: {ex.Message}");
        }
    }

    public async Task<Result<IEnumerable<CategoryDto>>> GetMainCategoriesWithProductsAsync(int count)
    {
        try
        {
            var response = await _httpClient.GetAsync(ApiRoutes.Categories.GetMainCategoriesWithProducts.Replace("{count}", count.ToString()));
            
            if (!response.IsSuccessStatusCode)
            {
                var errorText = await response.Content.ReadAsStringAsync();
                return Result<IEnumerable<CategoryDto>>.FailureResult($"Failed to get main categories: {errorText}");
            }

            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<Result<IEnumerable<CategoryDto>>>(content, _jsonOptions);

            return result ?? Result<IEnumerable<CategoryDto>>.FailureResult("Failed to deserialize response.");
        }
        catch (Exception ex)
        {
            return Result<IEnumerable<CategoryDto>>.FailureResult($"Error getting main categories: {ex.Message}");
        }
    }

    public async Task<Result<IEnumerable<CategoryDto>>> GetMainCategoriesAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync(ApiRoutes.Categories.GetMainCategories);
            
            if (!response.IsSuccessStatusCode)
            {
                var errorText = await response.Content.ReadAsStringAsync();
                return Result<IEnumerable<CategoryDto>>.FailureResult($"Failed to get main categories: {errorText}");
            }

            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<Result<IEnumerable<CategoryDto>>>(content, _jsonOptions);

            return result ?? Result<IEnumerable<CategoryDto>>.FailureResult("Failed to deserialize response.");
        }
        catch (Exception ex)
        {
            return Result<IEnumerable<CategoryDto>>.FailureResult($"Error getting main categories: {ex.Message}");
        }
    }

    public async Task<Result<IEnumerable<CategoryDto>>> GetSubCategoriesAsync(Guid parentId)
    {
        try
        {
            var response = await _httpClient.GetAsync(ApiRoutes.Categories.GetSubCategories.Replace("{parentId}", parentId.ToString()));
            
            if (!response.IsSuccessStatusCode)
            {
                var errorText = await response.Content.ReadAsStringAsync();
                return Result<IEnumerable<CategoryDto>>.FailureResult($"Failed to get sub categories: {errorText}");
            }

            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<Result<IEnumerable<CategoryDto>>>(content, _jsonOptions);

            return result ?? Result<IEnumerable<CategoryDto>>.FailureResult("Failed to deserialize response.");
        }
        catch (Exception ex)
        {
            return Result<IEnumerable<CategoryDto>>.FailureResult($"Error getting sub categories: {ex.Message}");
        }
    }

    public async Task<Result<CategoryDto>> CreateAsync(CreateCategoryDto category, CreateImageDto imageFile)
    {
        try
        {
            // استخدام MultipartFormDataContent لإرسال البيانات كـ FormData
            using var formData = new MultipartFormDataContent();
            formData.Add(new StringContent(category.Name), "Name");
            formData.Add(new StringContent(category.Description ?? ""), "Description");
            
            if (category.ParentCategoryId.HasValue)
                formData.Add(new StringContent(category.ParentCategoryId.Value.ToString()), "ParentCategoryId");
            
            if (imageFile != null)
            {
                var streamContent = new ByteArrayContent(imageFile.FileContent);
                streamContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(imageFile.ContentType ?? "image/jpeg");
                formData.Add(streamContent, "Image", imageFile.FileName);
            }

            var response = await _httpClient.PostAsync(ApiRoutes.Categories.Create, formData);
            
            if (!response.IsSuccessStatusCode)
            {
                var errorText = await response.Content.ReadAsStringAsync();
                return Result<CategoryDto>.FailureResult($"Failed to create category: {errorText}");
            }

            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<Result<CategoryDto>>(content, _jsonOptions);

            return result ?? Result<CategoryDto>.FailureResult("Failed to deserialize response.");
        }
        catch (Exception ex)
        {
            return Result<CategoryDto>.FailureResult($"Error creating category: {ex.Message}");
        }
    }

    public async Task<Result<CategoryDto>> UpdateAsync(Guid categoryId, CategoryDto category, CreateImageDto? imageFile = null)
    {
        try
        {
            // استخدام MultipartFormDataContent لإرسال البيانات كـ FormData
            using var formData = new MultipartFormDataContent();
            formData.Add(new StringContent(category.Id.ToString()), "Id");
            formData.Add(new StringContent(category.Name), "Name");
            formData.Add(new StringContent(category.Description ?? ""), "Description");
            
            if (category.ParentCategoryId.HasValue)
                formData.Add(new StringContent(category.ParentCategoryId.Value.ToString()), "ParentCategoryId");
            
            if (imageFile != null)
            {
                var streamContent = new ByteArrayContent(imageFile.FileContent);
                streamContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(imageFile.ContentType ?? "image/jpeg");
                formData.Add(streamContent, "Image", imageFile.FileName);
            }

            var response = await _httpClient.PutAsync(
                ApiRoutes.Categories.Update.Replace("{id}", categoryId.ToString()), 
                formData);
            
            if (!response.IsSuccessStatusCode)
            {
                var errorText = await response.Content.ReadAsStringAsync();
                return Result<CategoryDto>.FailureResult($"Failed to update category: {errorText}");
            }

            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<Result<CategoryDto>>(content, _jsonOptions);

            return result ?? Result<CategoryDto>.FailureResult("Failed to deserialize response.");
        }
        catch (Exception ex)
        {
            return Result<CategoryDto>.FailureResult($"Error updating category: {ex.Message}");
        }
    }

    public async Task<Result<bool>> DeleteAsync(Guid categoryId)
    {
        try
        {
            var response = await _httpClient.DeleteAsync(ApiRoutes.Categories.Delete.Replace("{id}", categoryId.ToString()));
            
            if (!response.IsSuccessStatusCode)
            {
                var errorText = await response.Content.ReadAsStringAsync();
                return Result<bool>.FailureResult($"Failed to delete category: {errorText}");
            }

            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<Result<bool>>(content, _jsonOptions);

            return result ?? Result<bool>.FailureResult("Failed to deserialize response.");
        }
        catch (Exception ex)
        {
            return Result<bool>.FailureResult($"Error deleting category: {ex.Message}");
        }
    }
}