using cf.Application.DTOs.CafeInfo;
using cf.Application.Services.Abstract;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace cf.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CafeInfosController : BaseController
    {
        private readonly ICafeInfoServices _cafeInfoServices;


        public CafeInfosController(ICafeInfoServices cafeInfoServices)
        {
            _cafeInfoServices = cafeInfoServices;

        }

        [HttpGet]
        public async Task<IActionResult> GetAllCafeInfo()
        {
            var result = await _cafeInfoServices.GetAllCafeInfo();
            return CreateResponse(result);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetByIdCafeInfo(int id)
        {
            var result = await _cafeInfoServices.GetByIdCafeInfo(id);
            return CreateResponse(result);
        }
        [Authorize(Roles =("admin"))]
        [HttpPost("insertCafeInfo")]
        public async Task<IActionResult> InsertCafeInfo(CreateCafeInfoDto dto)
        {
            var result = await _cafeInfoServices.AddCafeInfo(dto);
            return CreateResponse(result);
        }
        [Authorize(Roles = ("admin"))]
        [HttpPut("updateCafeInfo")]
        public async Task<IActionResult> UpdateCafeInfi(UpdateCafeInfoDto dto)
        {
            var result = await _cafeInfoServices.UpdateCafeInfo(dto);
            return CreateResponse(result);
        }
        [Authorize(Roles = ("admin"))]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCafeInfo(int id)
        {
            var result = await _cafeInfoServices.DeleteCafeInfo(id);
            return CreateResponse(result);
        }
    }
}
