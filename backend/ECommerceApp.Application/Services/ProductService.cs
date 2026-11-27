using ECommerceApp.Application.Common;
using ECommerceApp.Application.Dtos;
using ECommerceApp.Application.Dtos.Common;
using ECommerceApp.Application.Interfaces;
using ECommerceApp.Domain.Entities;
using ECommerceApp.Domain.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;

namespace ECommerceApp.Application.Services;

public class ProductService : IProductService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IImageStorageService _imageStorageService;
    private readonly IEmailService _emailService;
    private readonly ILogger<ProductService> _logger;
    private readonly IConfiguration _configuration;
    
    private readonly IVideoStorageService _videoStorageService;
    
    public ProductService(IUnitOfWork unitOfWork, IImageStorageService imageStorageService, IVideoStorageService videoStorageService, IEmailService emailService, ILogger<ProductService> logger, IConfiguration configuration)
    {
        _unitOfWork = unitOfWork;
        _imageStorageService = imageStorageService;
        _videoStorageService = videoStorageService;
        _emailService = emailService;
        _logger = logger;
        _configuration = configuration;
    }

    public async Task<ProductDto> GetByIdAsync(Guid id)
    {
        var product = await _unitOfWork.Products.GetProductWithDetailsAsync(id);
        if (product == null) throw new Exception("Product not found");

        return MapToDto(product);
    }

    public async Task<ProductDto> GetBySlugAsync(string slug)
    {
        var normalized = SlugHelper.Slugify(slug);
        var products = await _unitOfWork.Products.GetAllWithDetailsAsync();
        var product = products.FirstOrDefault(p =>
            SlugHelper.Slugify(p.Slug) == normalized ||
            SlugHelper.Slugify(p.NameEn) == normalized ||
            SlugHelper.Slugify(p.Name) == normalized ||
            string.Equals($"product-{p.Id:N}", normalized, StringComparison.OrdinalIgnoreCase));

        if (product == null) throw new Exception("Product not found");
        return MapToDto(product);
    }

    public async Task<PaginatedList<ProductDto>> GetAllAsync(int pageIndex = 1, int pageSize = 10)
    {
        var products = await _unitOfWork.Products.GetAllWithDetailsAsync();
        var productDtos = products.Select(MapToDto).ToList();

        return new PaginatedList<ProductDto>
        {
            Items = productDtos.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList(),
            PageIndex = pageIndex,
            TotalCount = productDtos.Count,
            TotalPages = (int)Math.Ceiling(productDtos.Count / (double)pageSize)
        };
    }
    
    private async Task CheckLowStockAndNotifyAsync(Product product)
    {
        try
        {
            // الحصول على حد المخزون المنخفض من الإعدادات (افتراضي: 10)
            var lowStockThreshold = _configuration["LowStockSettings:Threshold"] != null ? int.Parse(_configuration["LowStockSettings:Threshold"]) : 0;
            
            if (product.StockQuantity <= lowStockThreshold)
            {
                // الحصول على بريد المدير من الإعدادات
                var adminEmail = _configuration["EmailSettings:AdminEmail"];
                
                if (!string.IsNullOrEmpty(adminEmail))
                {
                    await _emailService.SendLowStockAlertEmailAsync(product.Name, product.StockQuantity, lowStockThreshold);
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send low stock alert for product {ProductName}", product.Name);
        }
    }

    public async Task<ProductDto> CreateAsync(CreateProductDto createProductDto)
    {
        var product = new Product
        {
            Name = createProductDto.Name,
            NameAr = createProductDto.NameAr,
            NameEn = createProductDto.NameEn,
            DescriptionAr = createProductDto.DescriptionAr,
            DescriptionEn = createProductDto.DescriptionEn,
            Slug = SlugHelper.Slugify(createProductDto.Slug ?? createProductDto.NameEn ?? createProductDto.Name),
            Description = createProductDto.Description,
            BasePrice = createProductDto.BasePrice,
            StockQuantity = createProductDto.StockQuantity,
            CategoryId = createProductDto.CategoryId,
            IsAvailable = true,
            CreatedAt = DateTime.UtcNow
        };

        if (createProductDto.Images != null && createProductDto.Images.Any())
        {
            product.Images = new List<Image>();
            foreach (var imageDto in createProductDto.Images)
            {
                var imagePath = await _imageStorageService.SaveImageAsync(imageDto.FileContent, imageDto.FileName);
                product.Images.Add(new Image
                {
                    Url = imagePath,
                    AltText = imageDto.AltText,
                    FileName = imageDto.FileName,
                });

            }
        }

        if (createProductDto.Videos != null && createProductDto.Videos.Any())
        {
            product.Videos = new List<Video>();
            foreach (var videoDto in createProductDto.Videos)
            {
                var videoPath = await _videoStorageService.SaveVideoAsync(videoDto.FileContent, videoDto.FileName);
                product.Videos.Add(new Video
                {
                    Url = videoPath,
                    AltText = videoDto.AltText,
                    FileName = videoDto.FileName,
                });
            }
        }

        if (createProductDto.YouTubeVideoUrls != null && createProductDto.YouTubeVideoUrls.Any())
        {
            if (product.Videos == null) product.Videos = new List<Video>();
            foreach (var url in createProductDto.YouTubeVideoUrls)
            {
                if (!string.IsNullOrWhiteSpace(url))
                {
                    product.Videos.Add(new Video
                    {
                        Url = string.Empty,
                        ExternalUrl = url.Trim(),
                        Type = VideoType.YouTube,
                        FileName = "YouTube Video",
                        AltText = "YouTube Video"
                    });
                }
            }
        }

        // Handle specifications
        if (createProductDto.Specifications != null && createProductDto.Specifications.Any())
        {
            product.Specifications = new List<ProductSpecification>();
            foreach (var specDto in createProductDto.Specifications)
            {
                product.Specifications.Add(new ProductSpecification
                {
                    Name = specDto.Name,
                    Value = specDto.Value,
                    Unit = specDto.Unit,
                    DisplayOrder = specDto.DisplayOrder,
                    CreatedAt = DateTime.UtcNow
                });
            }
        }

        await _unitOfWork.Products.AddAsync(product);
        await _unitOfWork.SaveChangesAsync();

        return MapToDto(product);
    }

    public async Task<ProductDto> UpdateAsync(UpdateProductDto updateProductDto)
    {
        var product = await _unitOfWork.Products.GetProductWithDetailsAsync(updateProductDto.Id);
        if (product == null) throw new Exception("Product not found");

        product.Name = updateProductDto.Name;
        product.NameAr = updateProductDto.NameAr;
        product.NameEn = updateProductDto.NameEn;
        product.DescriptionAr = updateProductDto.DescriptionAr;
        product.DescriptionEn = updateProductDto.DescriptionEn;
        product.Slug = SlugHelper.Slugify(updateProductDto.Slug ?? updateProductDto.NameEn ?? updateProductDto.Name);
        product.Description = updateProductDto.Description;
        product.BasePrice = updateProductDto.BasePrice;
        product.StockQuantity = updateProductDto.StockQuantity;
        product.CategoryId = updateProductDto.CategoryId;
        product.UpdatedAt = DateTime.UtcNow;
        product.DiscountedPrice = updateProductDto.DiscountedPrice;
        product.IsAvailable = updateProductDto.IsAvailable;

        // Handle image updates
        if (updateProductDto.RemovedImageIds != null)
        {
            foreach (var imageId in updateProductDto.RemovedImageIds)
            {
                var image = product.Images.FirstOrDefault(i => i.Id == imageId);
                if (image != null)
                {
                    await _imageStorageService.DeleteImageAsync(image.Url);
                    await _unitOfWork.Images.DeleteAsync(image);
                    product.Images.Remove(image);
                }
            }
        }

        if (updateProductDto.NewImages != null)
        {
            if (product.Images == null) product.Images = new List<Image>();
            foreach (var imageDto in updateProductDto.NewImages)
            {
                var imagePath = await _imageStorageService.SaveImageAsync(imageDto.FileContent, imageDto.FileName);
                product.Images.Add(new Image
                {
                    Url = imagePath,
                    AltText = imageDto.AltText,
                    FileName = imageDto.FileName,
                });
            }
        }

        // Handle video updates
        if (updateProductDto.RemovedVideoIds != null)
        {
            foreach (var videoId in updateProductDto.RemovedVideoIds)
            {
                var video = product.Videos?.FirstOrDefault(v => v.Id == videoId);
                if (video != null)
                {
                    await _videoStorageService.DeleteVideoAsync(video.Url);
                    await _unitOfWork.Videos.DeleteAsync(video);
                    product.Videos.Remove(video);
                }
            }
        }

        if (updateProductDto.NewVideos != null)
        {
            if (product.Videos == null) product.Videos = new List<Video>();
            foreach (var videoDto in updateProductDto.NewVideos)
            {
                var videoPath = await _videoStorageService.SaveVideoAsync(videoDto.FileContent, videoDto.FileName);
                product.Videos.Add(new Video
                {
                    Url = videoPath,
                    AltText = videoDto.AltText,
                    FileName = videoDto.FileName,
                });
            }
        }

        // Handle specifications updates
        if (updateProductDto.RemovedSpecificationIds != null)
        {
            foreach (var specId in updateProductDto.RemovedSpecificationIds)
            {
                var specification = product.Specifications?.FirstOrDefault(s => s.Id == specId);
                if (specification != null)
                {
                    product.Specifications.Remove(specification);
                }
            }

        if (updateProductDto.NewYouTubeVideoUrls != null)
        {
            if (product.Videos == null) product.Videos = new List<Video>();
            foreach (var url in updateProductDto.NewYouTubeVideoUrls)
            {
                 if (!string.IsNullOrWhiteSpace(url))
                {
                    product.Videos.Add(new Video
                    {
                        Url = string.Empty,
                        ExternalUrl = url.Trim(),
                        Type = VideoType.YouTube,
                        FileName = "YouTube Video",
                        AltText = "YouTube Video"
                    });
                }
            }
        }
        }

        if (updateProductDto.Specifications != null)
        {
            if (product.Specifications == null) product.Specifications = new List<ProductSpecification>();
            
            foreach (var specDto in updateProductDto.Specifications)
            {
                if (specDto.Id != Guid.Empty)
                {
                    // Update existing specification
                    var existingSpec = product.Specifications.FirstOrDefault(s => s.Id == specDto.Id);
                    if (existingSpec != null)
                    {
                        existingSpec.Name = specDto.Name;
                        existingSpec.Value = specDto.Value;
                        existingSpec.Unit = specDto.Unit;
                        existingSpec.DisplayOrder = specDto.DisplayOrder;
                        existingSpec.UpdatedAt = DateTime.UtcNow;
                    }
                }
                else
                {
                    // Add new specification
                    product.Specifications.Add(new ProductSpecification
                    {
                        Name = specDto.Name,
                        Value = specDto.Value,
                        Unit = specDto.Unit,
                        DisplayOrder = specDto.DisplayOrder,
                        ProductId = product.Id,
                        CreatedAt = DateTime.UtcNow
                    });
                }
            }
        }

        await _unitOfWork.SaveChangesAsync();
        
        // التحقق من المخزون المنخفض وإرسال تنبيه
        await CheckLowStockAndNotifyAsync(product);
        
        return MapToDto(product);
    }

    public async Task DeleteAsync(Guid id)
    {
        var product = await _unitOfWork.Products.GetProductWithDetailsAsync(id);
        if (product == null) throw new Exception("Product not found");

        // Delete associated images
        if (product.Images != null)
        {
            foreach (var image in product.Images)
            {
                await _imageStorageService.DeleteImageAsync(image.Url);
                await _unitOfWork.Images.DeleteAsync(image);
            }
        }

        // Delete associated videos
        if (product.Videos != null)
        {
            foreach (var video in product.Videos)
            {
                await _videoStorageService.DeleteVideoAsync(video.Url);
                await _unitOfWork.Videos.DeleteAsync(video);
            }
        }

        await _unitOfWork.Products.DeleteAsync(product);
        await _unitOfWork.SaveChangesAsync();
    }

    private ProductDto MapToDto(Product product)
    {
        return new ProductDto
        {
            Id = product.Id,
            Name = product.Name,
            NameAr = product.NameAr ?? product.Name,
            NameEn = product.NameEn ?? product.Name,
            DescriptionAr = product.DescriptionAr ?? product.Description,
            DescriptionEn = product.DescriptionEn ?? product.Description,
            Slug = SlugHelper.Resolve(product.NameEn, product.Name, product.Id, "product"),
            CategorySlug = product.Category != null
                ? SlugHelper.Resolve(product.Category.NameEn, product.Category.Name, product.Category.Id, "category")
                : string.Empty,
            Description = product.Description,
            BasePrice = product.BasePrice,
            DiscountedPrice = product.DiscountedPrice,
            StockQuantity = product.StockQuantity,
            IsAvailable = product.IsAvailable,
            ImageUrls = product.Images?.Select(s => s.Url).ToList(),
            CategoryId = product.CategoryId.HasValue ? (Guid)product.CategoryId.Value : Guid.Empty,
            CategoryName = product.Category?.Name,
            CategoryNameAr = product.Category?.NameAr ?? product.Category?.Name,
            CategoryNameEn = product.Category?.NameEn ?? product.Category?.Name,
            CreatedAt = product.CreatedAt,
            UpdatedAt = product.UpdatedAt,
            Images = product.Images?.Select(i => new ImageDto
            {
                Id = i.Id,
                FilePath = i.Url,
                FileName = i.FileName,
            }).ToList(),
            Videos = product.Videos?.Select(v => new VideoDto
            {
                Id = v.Id,
                FilePath = v.Url,
                FileName = v.FileName,
                ExternalUrl = v.ExternalUrl,
                Type = v.Type
            }).ToList(),
            Specifications = product.Specifications?.OrderBy(s => s.DisplayOrder).Select(s => new ProductSpecificationDto
            {
                Id = s.Id,
                Name = s.Name,
                NameAr = SpecificationLocalizer.ArabicName(s.Name),
                NameEn = s.Name,
                Value = s.Value,
                ValueAr = SpecificationLocalizer.ArabicValue(s.Value),
                ValueEn = s.Value,
                Unit = s.Unit,
                UnitAr = SpecificationLocalizer.ArabicUnit(s.Unit),
                UnitEn = s.Unit,
                DisplayOrder = s.DisplayOrder,
                ProductId = s.ProductId,
                CreatedAt = s.CreatedAt,
                UpdatedAt = s.UpdatedAt
            }).ToList() ?? new List<ProductSpecificationDto>()
        };
    }

    public async Task<PaginatedList<ProductDto>> GetByCategoryAsync(Guid categoryId, int pageIndex = 1, int pageSize = 10)
    {
        var products = await _unitOfWork.Products.GetProductsByCategoryAsync(categoryId);
        var productDtos = products.Select(MapToDto).ToList();

        return new PaginatedList<ProductDto>
        {
            Items = productDtos.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList(),
            PageIndex = pageIndex,
            TotalCount = productDtos.Count,
            TotalPages = (int)Math.Ceiling(productDtos.Count / (double)pageSize)
        };
    }

    public async Task<PaginatedList<ProductDto>> SearchAsync(string searchTerm, int pageIndex = 1, int pageSize = 10)
    {
        var products = await _unitOfWork.Products.GetProductsByNameAsync(searchTerm);
        var productDtos = products.Select(MapToDto).ToList();

        return new PaginatedList<ProductDto>
        {
            Items = productDtos.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList(),
            PageIndex = pageIndex,
            TotalCount = productDtos.Count,
            TotalPages = (int)Math.Ceiling(productDtos.Count / (double)pageSize)
        };
    }

    public async Task<PaginatedList<ProductDto>> GetByFiltersAsync(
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
        var query = await _unitOfWork.Products.GetAllWithDetailsAsync();
        
        // Apply filters
        if (minPrice.HasValue)
            query = query.Where(p => p.BasePrice >= minPrice.Value).ToList();
        
        if (maxPrice.HasValue)
            query = query.Where(p => p.BasePrice <= maxPrice.Value).ToList();
        
        if (inStock.HasValue)
            query = query.Where(p => inStock.Value ? p.StockQuantity > 0 : p.StockQuantity == 0).ToList();
        
        if (hasDiscount.HasValue)
            query = query.Where(p => hasDiscount.Value ? p.DiscountedPrice.HasValue : !p.DiscountedPrice.HasValue).ToList();
        
        if (categoryIds != null && categoryIds.Any())
            query = query.Where(p => categoryIds.Contains(p.CategoryId.HasValue ? (Guid)p.CategoryId.Value : Guid.Empty)).ToList();

        // Apply sorting
        query = sortBy?.ToLower() switch
        {
            "baseprice" => ascending ? query.OrderBy(p => p.BasePrice).ToList() : query.OrderByDescending(p => p.BasePrice).ToList(),
            "name" => ascending ? query.OrderBy(p => p.Name).ToList() : query.OrderByDescending(p => p.Name).ToList(),
            "created" => ascending ? query.OrderBy(p => p.CreatedAt).ToList() : query.OrderByDescending(p => p.CreatedAt).ToList(),
            _ => query.OrderByDescending(p => p.CreatedAt).ToList()
        };

        var totalCount = query.Count;
        var items = query.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();

        return new PaginatedList<ProductDto>
        {
            Items = items.Select(MapToDto).ToList(),
            PageIndex = pageIndex,
            TotalCount = totalCount,
            TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
        };
    }
}