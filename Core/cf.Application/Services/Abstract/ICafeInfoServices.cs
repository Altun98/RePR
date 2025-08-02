using cf.Application.DTOs.CafeInfo;
using cf.Application.DTOs.CafeInfoDtos;
using cf.Application.DTOs.ResponseDtos;
using cf.Application.DTOs.ResponseDtos.DeleteResponseDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cf.Application.Services.Abstract
{
    public interface ICafeInfoServices
    {
        Task<ResponseDto> AddCafeInfo(CreateCafeInfoDto dto);
        Task<ResponseDto> UpdateCafeInfo(UpdateCafeInfoDto dto);
        Task<ResponseDto> DeleteCafeInfo(int id);
        Task<ResponseDto<List<ResultCafeInfoDto>>> GetAllCafeInfo();
        Task<ResponseDto<DetailCafeInfoDto>> GetByIdCafeInfo(int id);
    }
}
