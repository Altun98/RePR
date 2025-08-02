using cf.Application.DTOs.ResponseDtos;
using cf.Application.DTOs.ResponseDtos.DeleteResponseDto;
using cf.Application.DTOs.UserDtos;
using cf.Application.Interfaces;
using cf.Application.Services.Abstract;
using cf.Application.Validators.User;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cf.Application.Services.Concrete
{
    public class UserService : IUserServices
    {
        private readonly IUserRepository _userRepository;
        private readonly IResponseFactory _responseFactory;
        private readonly IValidator<RegisterDto> _userValidatior;
        public UserService(IUserRepository userRepository,
            IResponseFactory responseFactory,
            IValidator<RegisterDto> userValidatior)
        {
            _userRepository = userRepository;
            _responseFactory = responseFactory;
            _userValidatior = userValidatior;
        }

        public async Task<ResponseDto> AddRoleToUser(string emil, string roleName)
        {
            try
            {
                var result = await _userRepository.AddRoleToUserAsync(emil, roleName);
                if (result)
                    return _responseFactory.Success("istifadeciye rol elave edildi");
                return _responseFactory.BadRequest("Xeta bas verdi");
            }
            catch (Exception)
            {

                return _responseFactory.Fail();
            }
        }

        public async Task<ResponseDto> CreateRole(string roleName)
        {
            try
            {
                var result = await _userRepository.CreateRoleAsync(roleName);
                if (result)
                    return _responseFactory.Success();
                return _responseFactory.BadRequest();
            }
            catch (Exception)
            {
                return _responseFactory.Fail();
            }
        }

        public async Task<ResponseDto<object>> Register(RegisterDto dto)
        {
            try
            {
                var validate = await _userValidatior.ValidateAsync(dto);
                if (!validate.IsValid)
                {
                    return _responseFactory.FailValidation<object>(validate);
                }
                var user = await _userRepository.RegisterAsync(dto);
                return _responseFactory.Success<object>(user);
            }
            catch (Exception)
            {
                return _responseFactory.Fail<object>();
            }
        }

        public async Task<ResponseDto<object>> RegisterDefault(RegisterDto dto)
        {
         try
            {
                var validate = await _userValidatior.ValidateAsync(dto);
                if (!validate.IsValid)
                {
                    return _responseFactory.FailValidation<object>(validate);
                }
                var result = await _userRepository.RegisterAsync(dto);
                if (result.Succeeded)
                {
                    var roleResult = await _userRepository.AddRoleToUserAsync(dto.Email,"user");
                    if(roleResult)
                        return _responseFactory.Success<object>(result,"Istifadeciye rol verildi");
                    return _responseFactory.Fail<object>("Rol verilerken xeta yarandi");
                }
                else
                {
                    return _responseFactory.Fail<object>();
                }
                    
            }
            catch (Exception)
            {
                return _responseFactory.Fail<object>();
            }
        }
    }
}
