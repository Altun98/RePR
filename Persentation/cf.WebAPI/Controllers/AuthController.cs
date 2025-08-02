using cf.Application.DTOs.AuthDtos;
using cf.Application.DTOs.UserDtos;
using cf.Application.Services.Abstract;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace cf.WebAPI.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : BaseController
    {
        private readonly IAuthServices _authServices;
        public AuthController(IAuthServices authServices)
        {
            _authServices = authServices;
        }
        [HttpPost("login")]
        public async Task<IActionResult> GenerateToken(LoginDto dto)
        {
            var result = await _authServices.GenerateToken(dto);
            return CreateResponse(result);
        }
    }
}
