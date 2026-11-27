using ECommerceApp.API.ViewModels;
using ECommerceApp.Application.Dtos;
using ECommerceApp.Application.Dtos.Common;
using ECommerceApp.Application.Interfaces;
using ECommerceApp.Infrastructure.ImageProcessing.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductController : ControllerBase
{
    private readonly IProductService _productService;
    private readonly IImageResizer _imageResizer;

    public ProductController(IProductService productService, IImageResizer imageResizer)
    {
        _productService = productService;
        _imageResizer = imageResizer;
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ProductDto>> GetById(Guid id)
    {
        try
        {
            var product = await _productService.GetByIdAsync(id);
            return Ok(product);
        }
        catch (Exception ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpGet("by-slug/{slug}")]
    public async Task<ActionResult<ProductDto>> GetBySlug(string slug)
    {
        try
        {
            var product = await _productService.GetBySlugAsync(slug);
            return Ok(product);
        }
        catch (Exception ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpGet]
    public async Task<ActionResult<PaginatedList<ProductDto>>> GetAll([FromQuery] int pageIndex = 1, [FromQuery] int pageSize = 10)
    {
        var products = await _productService.GetAllAsync(pageIndex, pageSize);
        return Ok(products);
    }

    [HttpGet("category/{categoryId}")]
    public async Task<ActionResult<PaginatedList<ProductDto>>> GetByCategory(Guid categoryId, [FromQuery] int pageIndex = 1, [FromQuery] int pageSize = 10)
    {
        var products = await _productService.GetByCategoryAsync(categoryId, pageIndex, pageSize);
        return Ok(products);
    }

    [HttpGet("search")]
    public async Task<ActionResult<PaginatedList<ProductDto>>> Search([FromQuery] string searchTerm, [FromQuery] int pageIndex = 1, [FromQuery] int pageSize = 10)
    {
        var products = await _productService.SearchAsync(searchTerm, pageIndex, pageSize);
        return Ok(products);
    }

    [HttpGet("filter")]
    public async Task<ActionResult<PaginatedList<ProductDto>>> GetByFilters(
        [FromQuery] decimal? minPrice = null,
        [FromQuery] decimal? maxPrice = null,
        [FromQuery] bool? inStock = null,
        [FromQuery] bool? hasDiscount = null,
        [FromQuery] List<Guid>? categoryIds = null,
        [FromQuery] string? sortBy = null,
        [FromQuery] bool ascending = true,
        [FromQuery] int pageIndex = 1,
        [FromQuery] int pageSize = 10)
    {
        var products = await _productService.GetByFiltersAsync(
            minPrice, maxPrice, inStock, hasDiscount, categoryIds, sortBy, ascending, pageIndex, pageSize);
        return Ok(products);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ActionResult<ProductDto>> Create([FromForm] CreateProductFromModel createProductDto)
    {
        try
        {
            var imgs = new List<CreateImageDto>();
            if (createProductDto.Images != null && createProductDto.Images.Count > 0)
            {
                foreach (var img in createProductDto.Images)
                {
                    using var imageStream = img.OpenReadStream();

                    // Resize the image
                    var resizedImage = await _imageResizer.ResizeImageAsync(imageStream);

                    imgs.Add(new CreateImageDto
                    {
                        FileName = img.FileName,
                        FileContent = resizedImage,
                        ContentType = img.ContentType
                    });
                }
            }


            var videos = new List<CreateVideoDto>();
            if (createProductDto.Videos != null && createProductDto.Videos.Count > 0)
            {
                foreach (var vid in createProductDto.Videos)
                {
                    using var videoStream = vid.OpenReadStream();
                    using var ms = new MemoryStream();
                    await videoStream.CopyToAsync(ms);
                    
                    videos.Add(new CreateVideoDto
                    {
                        FileName = vid.FileName,
                        FileContent = ms.ToArray(),
                        ContentType = vid.ContentType
                    });
                }
            }

            var specifications = new List<CreateProductSpecificationDto>();
            if (createProductDto.Specifications != null)
            {
                specifications = createProductDto.Specifications.Select(s => new CreateProductSpecificationDto
                {
                    Name = s.Name,
                    Value = s.Value,
                    Unit = s.Unit,
                    DisplayOrder = s.DisplayOrder
                }).ToList();
            }

            var dto = new CreateProductDto
            {
                Name = createProductDto.Name,
                NameAr = createProductDto.NameAr,
                NameEn = createProductDto.NameEn,
                DescriptionAr = createProductDto.DescriptionAr,
                DescriptionEn = createProductDto.DescriptionEn,
                Slug = createProductDto.Slug,
                Description = createProductDto.Description?? string.Empty,
                BasePrice = createProductDto.BasePrice,
                StockQuantity = createProductDto.StockQuantity,
                CategoryId = createProductDto.CategoryId,
                Images = imgs,
                Videos = videos,
                YouTubeVideoUrls = createProductDto.YouTubeVideoUrls ?? new List<string>(),
                Specifications = specifications
            };

            var product = await _productService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id}")]
    public async Task<ActionResult<ProductDto>> Update(Guid id, [FromForm] UpdateProductFromModel updateProductDto)
    {
        if (id != updateProductDto.Id)
            return BadRequest("ID mismatch");

        try
        {
            var imgs = new List<CreateImageDto>();
            if (updateProductDto.NewImages != null && updateProductDto.NewImages.Count > 0)
            {
                foreach (var img in updateProductDto.NewImages)
                {
                    using var imageStream = img.OpenReadStream();

                    // Resize the image
                    var resizedImage = await _imageResizer.ResizeImageAsync(imageStream);

                    imgs.Add(new CreateImageDto
                    {
                        FileName = img.FileName,
                        FileContent = resizedImage,
                        ContentType = img.ContentType
                    });
                }
            }

            var videos = new List<CreateVideoDto>();
            if (updateProductDto.NewVideos != null && updateProductDto.NewVideos.Count > 0)
            {
                foreach (var vid in updateProductDto.NewVideos)
                {
                    using var videoStream = vid.OpenReadStream();
                    using var ms = new MemoryStream();
                    await videoStream.CopyToAsync(ms);

                    videos.Add(new CreateVideoDto
                    {
                        FileName = vid.FileName,
                        FileContent = ms.ToArray(),
                        ContentType = vid.ContentType
                    });
                }
            }

            var specifications = new List<UpdateProductSpecificationDto>();
            if (updateProductDto.Specifications != null)
            {
                specifications = updateProductDto.Specifications.Select(s => new UpdateProductSpecificationDto
                {
                    Id = Guid.Empty, // New specification
                    Name = s.Name,
                    Value = s.Value,
                    Unit = s.Unit,
                    DisplayOrder = s.DisplayOrder
                }).ToList();
            }

            // Get existing product to remove all current specifications
            var existingProduct = await _productService.GetByIdAsync(updateProductDto.Id);
            var removedSpecificationIds = existingProduct?.Specifications?.Select(s => s.Id).ToList() ?? new List<Guid>();

            var dto = new UpdateProductDto
            {
                Id = updateProductDto.Id,
                Name = updateProductDto.Name,
                NameAr = updateProductDto.NameAr,
                NameEn = updateProductDto.NameEn,
                DescriptionAr = updateProductDto.DescriptionAr,
                DescriptionEn = updateProductDto.DescriptionEn,
                Slug = updateProductDto.Slug,
                Description = updateProductDto.Description,
                BasePrice = updateProductDto.BasePrice,
                StockQuantity = updateProductDto.StockQuantity,
                CategoryId = updateProductDto.CategoryId,
                NewImages = imgs,
                DiscountedPrice = updateProductDto.DiscountedPrice,
                IsAvailable = updateProductDto.IsAvailable,
                RemovedImageIds = updateProductDto.RemovedImageIds ?? new List<Guid>(),
                NewVideos = videos,
                NewYouTubeVideoUrls = updateProductDto.NewYouTubeVideoUrls ?? new List<string>(),
                RemovedVideoIds = updateProductDto.RemovedVideoIds ?? new List<Guid>(),
                Specifications = specifications,
                RemovedSpecificationIds = removedSpecificationIds
            };

            var product = await _productService.UpdateAsync(dto);
            return Ok(product);
        }
        catch (Exception ex)
        {
            return NotFound(ex.Message);
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        try
        {
            await _productService.DeleteAsync(id);
            return NoContent();
        }
        catch (Exception ex)
        {
            return NotFound(ex.Message);
        }
    }
}