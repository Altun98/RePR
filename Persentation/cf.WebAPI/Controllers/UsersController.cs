using cf.Application.DTOs.UserDtos;
using cf.Application.Services.Abstract;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace cf.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : BaseController
    {
        private readonly IUserServices _userServices;
        public UsersController(IUserServices userServices)
        {
            _userServices = userServices;
        }
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            var result = await _userServices.Register(dto);
            return CreateResponse(result);
        }
        [HttpPost("createRole")]
        public async Task<IActionResult> CreateRole(string roleName)
        {
            var result = await _userServices.CreateRole(roleName);
            return CreateResponse(result);
        }
        [HttpPost("addRoleToUser")]
        public async Task<IActionResult> AddRoleToUser(string email, string roleName)
        {
            var result = await _userServices.AddRoleToUser(email, roleName);
            return CreateResponse(result);
        }
        [HttpPost("registerDefault")]
        public async Task<IActionResult> RegisterDefault(RegisterDto dto)
        {
            var result = await _userServices.RegisterDefault(dto);
            return CreateResponse(result);
        }
    }
}
