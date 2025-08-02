using cf.Application.DTOs.CategoryDtos;
using cf.Application.DTOs.ResponseDtos;
using cf.Application.Interfaces;
using cf.Application.Services.Abstract;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace cf.WebAPI.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]


    public class CategoriesController : BaseController
    {
        private readonly ICategoryServices _categoryServices;
        private readonly ILogger<CategoriesController> _log;
        public CategoriesController(ICategoryServices categoryServices, ILogger<CategoriesController> log)
        {
            _categoryServices = categoryServices;
            _log = log;
        }

        [HttpGet]

        public async Task<IActionResult> GetAllCategories()
        {
            _log.LogInformation("GetAllCategories -Start");
            var result = await _categoryServices.GetAllCategories();
            _log.LogInformation("GetAllCategories -Finis" + result.Success + " | " + result.Message);
            _log.LogWarning("GetAllCategories - warning" + result.Success);
            return CreateResponse(result);

        }


        [HttpGet]
        public async Task<IActionResult> GetByIdCategory(int id)
        {
            var result = await _categoryServices.GetCategoryById(id);
            return CreateResponse(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetCategoriesWithMenuItem()
        {
            var result = await _categoryServices.GetCategoriesWithMenuItem();
            return CreateResponse(result);
        }
        [Authorize(Roles = "admin")]
        [HttpPost]
        public async Task<IActionResult> AddCategory(CreateCategoryDto dto)
        {
            _log.LogInformation("AddCategory -Start");
            var result = await _categoryServices.AddCategory(dto);
            _log.LogInformation("AddCategory -Finis"+result.Success +" | "+result.Message);
            return CreateResponse(result);
        }
        [Authorize(Roles = "admin")]
        [HttpPut]
        public async Task<IActionResult> UpdateCategory(UpdateCategoryDto dto)
        {
            var result = await _categoryServices.UpdateCategory(dto);
            return CreateResponse(result);
        }
        [Authorize(Roles = "admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategor(int id)
        {
            var result = await _categoryServices.DeleteCategory(id);
            return CreateResponse(result);
        }

    }
}
