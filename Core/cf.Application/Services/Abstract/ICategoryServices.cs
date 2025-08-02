using cf.Application.DTOs.CategoryDtos;
using cf.Application.DTOs.ResponseDtos;
using cf.Application.DTOs.ResponseDtos.DeleteResponseDto;

namespace cf.Application.Services.Abstract
{
    public interface ICategoryServices
    {
        Task<ResponseDto<List<ResultCategoryDto>>> GetAllCategories();
        Task<ResponseDto<DetailCategoryDto>> GetCategoryById(int id);
        Task<ResponseDto> AddCategory(CreateCategoryDto dto);
        Task<ResponseDto> UpdateCategory(UpdateCategoryDto dto);
        Task<ResponseDto> DeleteCategory(int id);
        Task<ResponseDto<List<ResultCategoriesWithMenuDto>>> GetCategoriesWithMenuItem();
    }
}
