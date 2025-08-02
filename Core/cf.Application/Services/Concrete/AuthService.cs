using cf.Application.DTOs.AuthDtos;
using cf.Application.DTOs.ResponseDtos.DeleteResponseDto;
using cf.Application.DTOs.UserDtos;
using cf.Application.Halpers;
using cf.Application.Interfaces;
using cf.Application.Services.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cf.Application.Services.Concrete
{
    public class AuthService : IAuthServices
    {
        private readonly IResponseFactory _responseFactory;
        private readonly TokenHalpers _tokenHalpers;
        private readonly IUserRepository _userRepository;
        public AuthService(IResponseFactory responseFactory,
            TokenHalpers tokenHalpers,
            IUserRepository userRepository)
        {
            _responseFactory = responseFactory;
            _tokenHalpers = tokenHalpers;
            _userRepository = userRepository;
        }

        public async Task<ResponseDto> GenerateToken(LoginDto dto)
        {
            try
            {
                var checkUser = await _userRepository.CheckUser(dto.Email);
                if (checkUser.Id != null)
                {
                    var user = await _userRepository.CheckUserWithPassword(dto);
                    if (user.Succeeded)
                    {
                        var tokendto = new TokenDto
                        {
                            Id = checkUser.Id,
                            Email = dto.Email,
                            Role = checkUser.Role,
                        };
                        string token = _tokenHalpers.GeneratorToken(tokendto);
                        return _responseFactory.Success($"{token}");
                    }
                    return _responseFactory.Fail("Istifadeci tapilmadi");
                }
                return _responseFactory.FailUnauthorized();

            }
            catch (Exception)
            {
                return _responseFactory.Fail();
            }
        }
    }
}
