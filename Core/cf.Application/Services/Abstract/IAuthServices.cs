using cf.Application.DTOs.AuthDtos;
using cf.Application.DTOs.ResponseDtos.DeleteResponseDto;
using cf.Application.DTOs.UserDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cf.Application.Services.Abstract
{
    public interface IAuthServices
    {
        Task<ResponseDto> GenerateToken(LoginDto dto);

    }
}
