using ECommerceApp.Application.Dtos;
using ECommerceApp.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceApp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CategorySpecificationTemplatesController : ControllerBase
    {
        private readonly CategorySpecificationTemplateService _templateService;
        private readonly ILogger<CategorySpecificationTemplatesController> _logger;

        public CategorySpecificationTemplatesController(
            CategorySpecificationTemplateService templateService,
            ILogger<CategorySpecificationTemplatesController> logger)
        {
            _templateService = templateService;
            _logger = logger;
        }

        /// <summary>
        /// Get all specification templates for a specific category
        /// </summary>
        /// <param name="categoryId">The category ID</param>
        /// <returns>List of specification templates</returns>
        [HttpGet("category/{categoryId:guid}")]
        public async Task<ActionResult<IEnumerable<CategorySpecificationTemplateDto>>> GetByCategoryId(Guid categoryId)
        {
            try
            {
                var templates = await _templateService.GetByCategoryIdAsync(categoryId);
                return Ok(templates);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving specification templates for category {CategoryId}", categoryId);
                return StatusCode(500, "An error occurred while retrieving specification templates");
            }
        }

        /// <summary>
        /// Get a specific specification template by ID
        /// </summary>
        /// <param name="id">The template ID</param>
        /// <returns>The specification template</returns>
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<CategorySpecificationTemplateDto>> GetById(Guid id)
        {
            try
            {
                var template = await _templateService.GetByIdAsync(id);
                if (template == null)
                {
                    return NotFound($"Specification template with ID {id} not found");
                }
                return Ok(template);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving specification template {TemplateId}", id);
                return StatusCode(500, "An error occurred while retrieving the specification template");
            }
        }

        /// <summary>
        /// Create a new specification template
        /// </summary>
        /// <param name="dto">The template creation data</param>
        /// <returns>The created template</returns>
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<CategorySpecificationTemplateDto>> Create([FromBody] CreateCategorySpecificationTemplateDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var template = await _templateService.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = template.Id }, template);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Invalid argument when creating specification template");
                return BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Invalid operation when creating specification template");
                return Conflict(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating specification template");
                return StatusCode(500, "An error occurred while creating the specification template");
            }
        }

        /// <summary>
        /// Update an existing specification template
        /// </summary>
        /// <param name="id">The template ID</param>
        /// <param name="dto">The template update data</param>
        /// <returns>The updated template</returns>
        [HttpPut("{id:guid}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<CategorySpecificationTemplateDto>> Update(Guid id, [FromBody] UpdateCategorySpecificationTemplateDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                dto.Id = id;
                var template = await _templateService.UpdateAsync(dto);
                if (template == null)
                {
                    return NotFound($"Specification template with ID {id} not found");
                }
                return Ok(template);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Invalid argument when updating specification template {TemplateId}", id);
                return BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Invalid operation when updating specification template {TemplateId}", id);
                return Conflict(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating specification template {TemplateId}", id);
                return StatusCode(500, "An error occurred while updating the specification template");
            }
        }

        /// <summary>
        /// Delete a specification template
        /// </summary>
        /// <param name="id">The template ID</param>
        /// <returns>No content if successful</returns>
        [HttpDelete("{id:guid}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                var success = await _templateService.DeleteAsync(id);
                if (!success)
                {
                    return NotFound($"Specification template with ID {id} not found");
                }
                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Invalid operation when deleting specification template {TemplateId}", id);
                return Conflict(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting specification template {TemplateId}", id);
                return StatusCode(500, "An error occurred while deleting the specification template");
            }
        }

        /// <summary>
        /// Reorder specification templates for a category
        /// </summary>
        /// <param name="categoryId">The category ID</param>
        /// <param name="templateIds">The ordered list of template IDs</param>
        /// <returns>No content if successful</returns>
        [HttpPost("category/{categoryId:guid}/reorder")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Reorder(Guid categoryId, [FromBody] List<Guid> templateIds)
        {
            try
            {
                if (templateIds == null || !templateIds.Any())
                {
                    return BadRequest("Template IDs list cannot be empty");
                }

                await _templateService.ReorderAsync(categoryId, templateIds);
                return NoContent();
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Invalid argument when reordering specification templates for category {CategoryId}", categoryId);
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error reordering specification templates for category {CategoryId}", categoryId);
                return StatusCode(500, "An error occurred while reordering the specification templates");
            }
        }
    }
}