using ECommerceApp.API.ViewModels;
using ECommerceApp.Application.Dtos;
using ECommerceApp.Application.Interfaces;
using ECommerceApp.Domain.Entities;
using ECommerceApp.Infrastructure.ImageProcessing.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoryController : ControllerBase
{
    private readonly ICategoryService _categoryService;
    private readonly IImageResizer _imageResizer;

    public CategoryController(ICategoryService categoryService, IImageResizer imageResizer)
    {
        _categoryService = categoryService;
        _imageResizer = imageResizer;
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<CategoryDto>> GetById(Guid id)
    {
        try
        {
            var category = await _categoryService.GetByIdAsync(id);
            return Ok(category);
        }
        catch (Exception ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpGet("by-slug/{slug}")]
    public async Task<ActionResult<CategoryDto>> GetBySlug(string slug)
    {
        var category = await _categoryService.GetBySlugAsync(slug);
        return Ok(category);
    }

    [HttpGet]
    public async Task<ActionResult<List<CategoryDto>>> GetAll()
    {
        var categories = await _categoryService.GetAllWithImagesAsync();
        return Ok(categories);
    }

    [HttpGet("main")]
    public async Task<ActionResult<List<CategoryDto>>> GetMainCategories()
    {
        var categories = await _categoryService.GetMainCategoriesAsync();
        return Ok(categories);
    }

    [HttpGet("mainWithProducts/{count}")]
    public async Task<ActionResult<List<CategoryDto>>> GetMainCategoriesWithProducts(int count)
    {
        var categories = await _categoryService.GetPopularCategoriesAsync(count);
        return Ok(categories);
    }

    [HttpGet("sub/{parentId}")]
    public async Task<ActionResult<List<CategoryDto>>> GetSubCategories(Guid parentId)
    {
        var categories = await _categoryService.GetSubCategoriesAsync(parentId);
        return Ok(categories);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ActionResult<CategoryDto>> Create([FromForm] CreateCategoryFormModel model)
    {
        try
        {
            CreateImageDto? imageDto = null;

            if (model.Image != null)
            {
                using var imageStream = model.Image.OpenReadStream();

                // Resize the image
                var resizedImage = await _imageResizer.ResizeImageAsync(imageStream);
                
                imageDto = new CreateImageDto
                {
                    FileName = model.Image.FileName,
                    FileContent = resizedImage,
                    ContentType = model.Image.ContentType,
                };
            }

            var dto = new CreateCategoryDto
            {
                Name = model.Name,
                NameAr = model.NameAr,
                NameEn = model.NameEn,
                DescriptionAr = model.DescriptionAr,
                DescriptionEn = model.DescriptionEn,
                Slug = model.Slug,
                Description = model.Description,
                ParentCategoryId = model.ParentCategoryId,
                Image = imageDto
            };
            
            var category = await _categoryService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = category.Data?.Id }, category);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id}")]
    public async Task<ActionResult<CategoryDto>> Update(Guid id, [FromForm] UpdateCategoryFormModel model)
    {
        if (id != model.Id)
            return BadRequest("ID mismatch");

        try
        {
            CreateImageDto? imageDto = null;

            if (model.Image != null)
            {
                using var imageStream = model.Image.OpenReadStream();

                // Resize the image
                var resizedImage = await _imageResizer.ResizeImageAsync(imageStream);

                imageDto = new CreateImageDto
                {
                    FileName = model.Image.FileName,
                    FileContent = resizedImage,
                    ContentType = model.Image.ContentType,
                };
            }

            var dto = new UpdateCategoryDto
            {
                Id = model.Id,
                Name = model.Name,
                NameAr = model.NameAr,
                NameEn = model.NameEn,
                DescriptionAr = model.DescriptionAr,
                DescriptionEn = model.DescriptionEn,
                Slug = model.Slug,
                Description = model.Description,
                ParentCategoryId = model.ParentCategoryId,
                NewImage = imageDto
            };
            
            var category = await _categoryService.UpdateAsync(dto);
            return Ok(category);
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
            var result = await _categoryService.DeleteAsync(id);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return NotFound(ex.Message);
        }
    }
}