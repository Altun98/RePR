using cf.Application.DTOs.MenuItemDtos;
using cf.Application.DTOs.ResponseDtos;
using cf.Application.DTOs.ResponseDtos.DeleteResponseDto;

namespace cf.Application.Services.Abstract
{
    public interface IMenuItemService
    {
        Task<ResponseDto<List<ResultMenuItemDto>>> GetAllMenuItems();
        Task<ResponseDto<DetailMenuItemDto>> GetByIdMenuItem(int id);
        Task<ResponseDto> AddMenuItem(CreateMenuItemDto dto);
        Task<ResponseDto> UpdateMenuItem(UpdateMenuItemDto dto);
        Task<ResponseDto> DeleteMenuItem(int id);
        
    }
}
