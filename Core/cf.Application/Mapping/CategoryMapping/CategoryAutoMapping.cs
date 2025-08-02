using AutoMapper;
using cf.Application.DTOs.CategoryDtos;
using cf.Application.DTOs.MenuItemDtos;
using cf.Domain.Entities;

namespace cf.Application.Mapping.CategoryMapping
{
    public class CategoryAutoMapping : Profile
    {
        public CategoryAutoMapping()
        {
            CreateMap<Category, CreateCategoryDto>().ReverseMap();
            CreateMap<Category, UpdateCategoryDto>().ReverseMap();
            CreateMap<Category, DetailCategoryDto>().ReverseMap();
            CreateMap<Category, ResultCategoryDto>().ReverseMap();
            CreateMap<Category, ResultCategoriesWithMenuDto>().ReverseMap();
        }
    }
}
