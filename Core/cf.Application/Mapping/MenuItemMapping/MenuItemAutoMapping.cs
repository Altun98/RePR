using AutoMapper;
using cf.Application.DTOs.MenuItemDtos;
using cf.Domain.Entities;

namespace cf.Application.Mapping.MenuItemMapping
{
    public class MenuItemAutoMapping : Profile
    {
        public MenuItemAutoMapping()
        {
            CreateMap<MenuItem, CreateMenuItemDto>().ReverseMap();
            CreateMap<MenuItem, UpdateMenuItemDto>().ReverseMap();
            CreateMap<MenuItem, ResultMenuItemDto>().ReverseMap();
            CreateMap<MenuItem, DetailMenuItemDto>().ReverseMap();
            CreateMap<MenuItem, CategoriesMenuItemDto>().ReverseMap();
        }
    }
}
