using cf.Application.DTOs.ResponseDtos;
using cf.Application.DTOs.ResponseDtos.DeleteResponseDto;
using cf.Application.DTOs.UserDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cf.Application.Services.Abstract
{
    public interface IUserServices
    {
        Task<ResponseDto<object>> Register(RegisterDto dto);
        Task<ResponseDto<object>> RegisterDefault(RegisterDto dto);
        Task<ResponseDto> CreateRole(string roleName);
        Task<ResponseDto> AddRoleToUser(string emil, string roleName);

    }
}
