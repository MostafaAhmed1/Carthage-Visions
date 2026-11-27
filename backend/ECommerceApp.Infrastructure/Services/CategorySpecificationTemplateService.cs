using AutoMapper;
using ECommerceApp.Application.Dtos;
using ECommerceApp.Domain.Entities;
using ECommerceApp.Domain.Interfaces;

namespace ECommerceApp.Application.Services;

public class CategorySpecificationTemplateService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CategorySpecificationTemplateService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<CategorySpecificationTemplateDto>> GetByCategoryIdAsync(Guid categoryId)
    {
        var templates = await _unitOfWork.CategorySpecificationTemplates.GetByCategoryIdOrderedAsync(categoryId);
        return _mapper.Map<IReadOnlyList<CategorySpecificationTemplateDto>>(templates);
    }

    public async Task<CategorySpecificationTemplateDto?> GetByIdAsync(Guid id)
    {
        var template = await _unitOfWork.CategorySpecificationTemplates.GetByIdAsync(id);
        return template != null ? _mapper.Map<CategorySpecificationTemplateDto>(template) : null;
    }

    public async Task<CategorySpecificationTemplateDto> CreateAsync(CreateCategorySpecificationTemplateDto createDto)
    {
        // Check if template with same name already exists for this category
        var exists = await _unitOfWork.CategorySpecificationTemplates
            .ExistsByNameAndCategoryAsync(createDto.Name, createDto.CategoryId);
        
        if (exists)
        {
            throw new InvalidOperationException($"مواصفة بالاسم '{createDto.Name}' موجودة بالفعل في هذه الفئة");
        }

        // If DisplayOrder is 0, set it to next available order
        if (createDto.DisplayOrder == 0)
        {
            var maxOrder = await _unitOfWork.CategorySpecificationTemplates
                .GetMaxDisplayOrderByCategoryAsync(createDto.CategoryId);
            createDto.DisplayOrder = maxOrder + 1;
        }

        var template = _mapper.Map<CategorySpecificationTemplate>(createDto);
        template.Id = Guid.NewGuid();
        template.CreatedAt = DateTime.UtcNow;

        await _unitOfWork.CategorySpecificationTemplates.AddAsync(template);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<CategorySpecificationTemplateDto>(template);
    }

    public async Task<CategorySpecificationTemplateDto> UpdateAsync(UpdateCategorySpecificationTemplateDto updateDto)
    {
        var template = await _unitOfWork.CategorySpecificationTemplates.GetByIdAsync(updateDto.Id);
        if (template == null)
        {
            throw new InvalidOperationException("قالب المواصفة غير موجود");
        }

        // Check if template with same name already exists for this category (excluding current)
        var exists = await _unitOfWork.CategorySpecificationTemplates
            .ExistsByNameAndCategoryAsync(updateDto.Name, template.CategoryId, updateDto.Id);
        
        if (exists)
        {
            throw new InvalidOperationException($"مواصفة بالاسم '{updateDto.Name}' موجودة بالفعل في هذه الفئة");
        }

        template.Name = updateDto.Name;
        template.Unit = updateDto.Unit;
        template.IsRequired = updateDto.IsRequired;
        template.DisplayOrder = updateDto.DisplayOrder;
        template.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.CategorySpecificationTemplates.UpdateAsync(template);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<CategorySpecificationTemplateDto>(template);
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var template = await _unitOfWork.CategorySpecificationTemplates.GetByIdAsync(id);
        if (template == null)
        {
            return false;
        }

        await _unitOfWork.CategorySpecificationTemplates.DeleteAsync(template);
        await _unitOfWork.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ReorderAsync(Guid categoryId, List<Guid> templateIds)
    {
        var templates = await _unitOfWork.CategorySpecificationTemplates.GetByCategoryIdAsync(categoryId);
        
        for (int i = 0; i < templateIds.Count; i++)
        {
            var template = templates.FirstOrDefault(t => t.Id == templateIds[i]);
            if (template != null)
            {
                template.DisplayOrder = i + 1;
                template.UpdatedAt = DateTime.UtcNow;
                await _unitOfWork.CategorySpecificationTemplates.UpdateAsync(template);
            }
        }

        await _unitOfWork.SaveChangesAsync();
        return true;
    }
}