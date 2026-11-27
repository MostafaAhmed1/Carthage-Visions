using AutoMapper;
using ECommerceApp.Application.Dtos;
using ECommerceApp.Domain.Entities;

namespace ECommerceApp.Application.Mappings;

public class CategorySpecificationTemplateMappingProfile : Profile
{
    public CategorySpecificationTemplateMappingProfile()
    {
        CreateMap<CategorySpecificationTemplate, CategorySpecificationTemplateDto>()
            .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category != null ? src.Category.Name : null));

        CreateMap<CreateCategorySpecificationTemplateDto, CategorySpecificationTemplate>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.Category, opt => opt.Ignore());

        CreateMap<UpdateCategorySpecificationTemplateDto, CategorySpecificationTemplate>()
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.CategoryId, opt => opt.Ignore())
            .ForMember(dest => dest.Category, opt => opt.Ignore());
    }
}