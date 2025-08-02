using cf.Application.DTOs.MenuItemDtos;
using cf.Application.DTOs.ResponseDtos;
using cf.Application.Services.Abstract;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace cf.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MenuItemsController(IMenuItemService _menuItemService) : BaseController
    {
        [HttpGet]
        public async Task<IActionResult> GetAllMenuItems()
        {
            var result = await _menuItemService.GetAllMenuItems();
            return CreateResponse(result);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetByIdMenuItem(int id)
        {
            var result = await _menuItemService.GetByIdMenuItem(id);
            return CreateResponse(result);
        }
        [HttpPost]
        public async Task<IActionResult> AddMenuItem(CreateMenuItemDto dto)
        {
            var result = await _menuItemService.AddMenuItem(dto);
           return CreateResponse(result);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMenuItem(int id)
        {
            var result = await _menuItemService.DeleteMenuItem(id);
            return CreateResponse(result);
        }
        [HttpPut]
        public async Task<IActionResult> UpdateMenuItem(UpdateMenuItemDto dto)
        {
            var result = await _menuItemService.UpdateMenuItem(dto);
            return CreateResponse(result);
        }
    }
}
