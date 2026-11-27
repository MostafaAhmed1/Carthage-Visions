using ECommerceApp.Application.Common;
using ECommerceApp.Application.Dtos;
using ECommerceApp.Application.Dtos.Common;
using Microsoft.AspNetCore.Components.Forms;
using System.Net.Http.Json;
using System.Text.Json;
using ECommerceApp.WebSite.Helpers;
using System.Globalization;

namespace ECommerceApp.WebSite.Services.Products;

public class ProductClientService : BaseClientService, IProductClientService
{
    public ProductClientService(HttpClient httpClient, JsonSerializerOptions jsonOptions) : base(httpClient, jsonOptions)
    {
    }

    public async Task<Result<ProductDto>> GetByIdAsync(Guid id)
    {
        try
        {
            var response = await _httpClient.GetAsync(ApiRoutes.Products.GetById.Replace("{id}", id.ToString()));
            if (response.IsSuccessStatusCode)
            {
                var product = await response.Content.ReadFromJsonAsync<ProductDto>(_jsonOptions);
                return Result<ProductDto>.SuccessResult(product!);
            }
            return Result<ProductDto>.FailureResult("فشل في جلب المنتج");
        }
        catch (Exception ex)
        {
            return Result<ProductDto>.FailureResult($"خطأ: {ex.Message}");
        }
    }

    public async Task<Result<PaginatedList<ProductDto>>> GetAllAsync(int pageIndex = 1, int pageSize = 10)
    {
        try
        {
            var response = await _httpClient.GetAsync(ApiRoutes.Products.GetAll.Replace("{pi}", pageIndex.ToString()).Replace("{ps}", pageSize.ToString()));

            if (response.IsSuccessStatusCode)
            {
                var products = await response.Content.ReadFromJsonAsync<PaginatedList<ProductDto>>(_jsonOptions);
                return Result<PaginatedList<ProductDto>>.SuccessResult(products!);
            }
            return Result<PaginatedList<ProductDto>>.FailureResult("فشل في جلب المنتجات");

        }
        catch (Exception ex)
        {
            return Result<PaginatedList<ProductDto>>.FailureResult($"خطأ: {ex.Message}");

        }
    }

    public async Task<Result<PaginatedList<ProductDto>>> GetByCategoryAsync(Guid categoryId, int pageIndex = 1, int pageSize = 10)
    {
        try
        {
            var response = await _httpClient.GetAsync(ApiRoutes.Products.GetByCategory.Replace("{category}",$"{categoryId}?pageIndex={pageIndex}&pageSize={pageSize}"));
            if (response.IsSuccessStatusCode)
            {
                var products = await response.Content.ReadFromJsonAsync<PaginatedList<ProductDto>>(_jsonOptions);
                return Result<PaginatedList<ProductDto>>.SuccessResult(products!);
            }
            return Result<PaginatedList<ProductDto>>.FailureResult("فشل في جلب المنتجات");
        }
        catch (Exception ex)
        {
            return Result<PaginatedList<ProductDto>>.FailureResult($"خطأ: {ex.Message}");

        }
    }

    public async Task<Result<PaginatedList<ProductDto>>> GetByFiltersAsync(
        decimal? minPrice = null,
        decimal? maxPrice = null,
        bool? inStock = null,
        bool? hasDiscount = null,
        List<Guid>? categoryIds = null,
        string? sortBy = null,
        bool ascending = true,
        int pageIndex = 1,
        int pageSize = 10)
    {
        try
        {
            var queryParams = new List<string>
            {
                $"pageIndex={pageIndex}",
                $"pageSize={pageSize}"
            };

            if (minPrice.HasValue)
                queryParams.Add($"minPrice={minPrice.Value.ToString(CultureInfo.InvariantCulture)}");
            if (maxPrice.HasValue)
                queryParams.Add($"maxPrice={maxPrice.Value.ToString(CultureInfo.InvariantCulture)}");
            if (inStock.HasValue)
                queryParams.Add($"inStock={inStock.Value}");
            if (hasDiscount.HasValue)
                queryParams.Add($"hasDiscount={hasDiscount.Value}");
            if (categoryIds != null && categoryIds.Any())
            {
                foreach (var categoryId in categoryIds)
                    queryParams.Add($"categoryIds={categoryId}");
            }
            if (!string.IsNullOrEmpty(sortBy))
                queryParams.Add($"sortBy={sortBy}");
            queryParams.Add($"ascending={ascending}");

            var queryString = string.Join("&", queryParams);
            var url = $"{ApiRoutes.Products.GetByFilters}?{queryString}";

            var response = await _httpClient.GetAsync(url);
            if (response.IsSuccessStatusCode)
            {
                var products = await response.Content.ReadFromJsonAsync<PaginatedList<ProductDto>>(_jsonOptions);
                return Result<PaginatedList<ProductDto>>.SuccessResult(products!);
            }
            return Result<PaginatedList<ProductDto>>.FailureResult("فشل في جلب المنتجات");
        }
        catch (Exception ex)
        {
            return Result<PaginatedList<ProductDto>>.FailureResult($"خطأ: {ex.Message}");
        }
    }

    public async Task<Result<PaginatedList<ProductDto>>> SearchAsync(string searchTerm, int pageIndex = 1, int pageSize = 10)
    {
        try
        {
            var response = await _httpClient.GetAsync(ApiRoutes.Products.Search.Replace("{searchTerm}", $"?searchTerm={Uri.EscapeDataString(searchTerm)}&pageIndex={pageIndex}&pageSize={pageSize}"));
            if (response.IsSuccessStatusCode)
            {
                var products = await response.Content.ReadFromJsonAsync<PaginatedList<ProductDto>>(_jsonOptions);
                return Result<PaginatedList<ProductDto>>.SuccessResult(products!);
            }
            return Result<PaginatedList<ProductDto>>.FailureResult("فشل في البحث عن المنتجات");
        }
        catch (Exception ex)
        {
            return Result<PaginatedList<ProductDto>>.FailureResult($"خطأ: {ex.Message}");
        }
    }

    public async Task<Result<ProductDto>> CreateAsync(ProductDto productDto, List<CreateImageDto> images, List<CreateVideoDto> videos, List<string> youTubeUrls, List<CreateProductSpecificationDto> specifications = null)
    {
        try
        {
            using var content = new MultipartFormDataContent();
            content.Add(new StringContent(productDto.Name), "Name");
            content.Add(new StringContent(productDto.Description), "Description");
            content.Add(new StringContent(productDto.BasePrice.ToString(CultureInfo.InvariantCulture)), "BasePrice");
            content.Add(new StringContent(productDto.DiscountedPrice?.ToString(CultureInfo.InvariantCulture) ?? "0"), "DiscountedPrice");
            content.Add(new StringContent(productDto.StockQuantity.ToString()), "StockQuantity");
            content.Add(new StringContent(productDto.CategoryId.ToString()), "CategoryId");

            // إضافة الصور
            for (int i = 0; i < images.Count; i++)
            {
                var file = images[i];
                var streamContent = new ByteArrayContent(file.FileContent);
                streamContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(file.ContentType ?? "image/jpeg");
                content.Add(streamContent, "Images", file.FileName);
            }

            // إضافة الفيديو
            if (videos != null && videos.Any())
            {
                for (int i = 0; i < videos.Count; i++)
                {
                    var file = videos[i];
                    var streamContent = new ByteArrayContent(file.FileContent);
                    streamContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(file.ContentType ?? "video/mp4");
                    content.Add(streamContent, "Videos", file.FileName);
                }
            }

            // إضافة روابط يوتيوب
            if (youTubeUrls != null && youTubeUrls.Any())
            {
                for (int i = 0; i < youTubeUrls.Count; i++)
                {
                    content.Add(new StringContent(youTubeUrls[i]), $"YouTubeVideoUrls[{i}]");
                }
            }

            // إضافة المواصفات
            if (specifications != null)
            {
                for (int i = 0; i < specifications.Count; i++)
                {
                    content.Add(new StringContent(specifications[i].Name), $"Specifications[{i}].Name");
                    content.Add(new StringContent(specifications[i].Value), $"Specifications[{i}].Value");
                    if (!string.IsNullOrEmpty(specifications[i].Unit))
                        content.Add(new StringContent(specifications[i].Unit), $"Specifications[{i}].Unit");
                    content.Add(new StringContent(specifications[i].DisplayOrder.ToString()), $"Specifications[{i}].DisplayOrder");
                }
            }

            var response = await _httpClient.PostAsync(ApiRoutes.Products.Create, content);
            if (response.IsSuccessStatusCode)
            {
                var product = await response.Content.ReadFromJsonAsync<ProductDto>(_jsonOptions);
                return Result<ProductDto>.SuccessResult(product!);
            }
            
            var errorContent = await response.Content.ReadAsStringAsync();
            return Result<ProductDto>.FailureResult($"فشل في إنشاء المنتج: {errorContent}");
        }
        catch (Exception ex)
        {
            return Result<ProductDto>.FailureResult($"خطأ: {ex.Message}");
        }
    }

    public async Task<Result<ProductDto>> UpdateAsync(Guid id, string name, string description, decimal basePrice, int stockQuantity, decimal? discountedPrice, bool isAvailable, Guid categoryId, List<CreateImageDto> newImages, List<Guid> removedImageIds, List<CreateVideoDto> newVideos, List<string> newYouTubeUrls, List<Guid> removedVideoIds, List<CreateProductSpecificationDto> specifications = null)
    {
        try
        {
            using var content = new MultipartFormDataContent();
            content.Add(new StringContent(id.ToString()), "Id");
            content.Add(new StringContent(name), "Name");
            content.Add(new StringContent(description), "Description");
            content.Add(new StringContent(basePrice.ToString(CultureInfo.InvariantCulture)), "BasePrice");
            content.Add(new StringContent(stockQuantity.ToString()), "StockQuantity");
            content.Add(new StringContent(categoryId.ToString()), "CategoryId");
            content.Add(new StringContent(isAvailable.ToString()), "IsAvailable");
            
            if (discountedPrice.HasValue)
                content.Add(new StringContent(discountedPrice.Value.ToString(CultureInfo.InvariantCulture)), "discountedPrice");

            // إضافة الصور الجديدة
            for (int i = 0; i < newImages.Count; i++)
            {
                var streamContent = new ByteArrayContent(newImages[i].FileContent);
                streamContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(newImages[i].ContentType ?? "image/jpeg");
                content.Add(streamContent, "NewImages", newImages[i].FileName);
            }

            // إضافة معرفات الصور المحذوفة
            for (int i = 0; i < removedImageIds.Count; i++)
            {
                content.Add(new StringContent(removedImageIds[i].ToString()), $"RemovedImageIds[{i}]");
            }

            // إضافة الفيديوهات الجديدة
            if (newVideos != null && newVideos.Any())
            {
                for (int i = 0; i < newVideos.Count; i++)
                {
                    var streamContent = new ByteArrayContent(newVideos[i].FileContent);
                    streamContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(newVideos[i].ContentType ?? "video/mp4");
                    content.Add(streamContent, "NewVideos", newVideos[i].FileName);
                }
            }

            // إضافة روابط يوتيوب الجديدة
            if (newYouTubeUrls != null && newYouTubeUrls.Any())
            {
                for (int i = 0; i < newYouTubeUrls.Count; i++)
                {
                    content.Add(new StringContent(newYouTubeUrls[i]), $"NewYouTubeVideoUrls[{i}]");
                }
            }

            // إضافة معرفات الفيديوهات المحذوفة
            if (removedVideoIds != null)
            {
                for (int i = 0; i < removedVideoIds.Count; i++)
                {
                    content.Add(new StringContent(removedVideoIds[i].ToString()), $"RemovedVideoIds[{i}]");
                }
            }

            // إضافة المواصفات
            if (specifications != null)
            {
                for (int i = 0; i < specifications.Count; i++)
                {
                    content.Add(new StringContent(specifications[i].Name), $"Specifications[{i}].Name");
                    
                    content.Add(new StringContent(specifications[i].Value), $"Specifications[{i}].Value");
                    
                    if (!string.IsNullOrWhiteSpace(specifications[i].Unit))
                        content.Add(new StringContent(specifications[i].Unit), $"Specifications[{i}].Unit");

                    content.Add(new StringContent(specifications[i].DisplayOrder.ToString()), $"Specifications[{i}].DisplayOrder");
                }
            }

            var response = await _httpClient.PutAsync(ApiRoutes.Products.Update.Replace("{id}", id.ToString()), content);
            if (response.IsSuccessStatusCode)
            {
                var product = await response.Content.ReadFromJsonAsync<ProductDto>(_jsonOptions);
                return Result<ProductDto>.SuccessResult(product!);
            }
            
            var errorContent = await response.Content.ReadAsStringAsync();
            return Result<ProductDto>.FailureResult($"فشل في تحديث المنتج: {errorContent}");
        }
        catch (Exception ex)
        {
            return Result<ProductDto>.FailureResult($"خطأ: {ex.Message}");
        }
    }

    public async Task<Result<bool>> DeleteAsync(Guid id)
    {
        try
        {
            var response = await _httpClient.DeleteAsync(ApiRoutes.Products.Delete.Replace("{id}", id.ToString()));
            if (response.IsSuccessStatusCode)
            {
                return Result<bool>.SuccessResult(true);

            }
            return Result<bool>.FailureResult("فشل في حذف المنتج");

        }
        catch (Exception ex)
        {
            return Result<bool>.FailureResult($"خطأ: {ex.Message}");

        }
    }
}