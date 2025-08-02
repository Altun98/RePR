using cf.Application.DTOs.ResponseDtos;
using cf.Application.DTOs.TableDtos;
using cf.Application.Services.Abstract;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace cf.WebAPI.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class TablesController(ITableServices _tableServices) : BaseController
    {
        [HttpGet]
        public async Task<IActionResult> GetAllTables()
        {
            var result = await _tableServices.GetAllTables();
            return CreateResponse(result);
        }
        [HttpGet]
        public async Task<IActionResult> GetAllActiveTables()
        {
            var result = await _tableServices.GetAllActiveTables();
            return CreateResponse(result);
        }
        [HttpGet]
        public async Task<IActionResult> GetByIdTable(int id)
        {
            var result = await _tableServices.GetByIdTable(id);
            return CreateResponse(result);
        }
        [HttpGet]
        public async Task<IActionResult> GetByTableNumber(int number)
        {
            var result = await _tableServices.GetByTableNumber(number);
            return CreateResponse(result);
        }
        [HttpGet]
        public async Task<IActionResult> GetByTableCodes(string code)
        {
            var result = await _tableServices.GetByTableCode(code);
            return CreateResponse(result);
        }

        [HttpPost]
        public async Task<IActionResult> AddTable(CreateTableDto dto)
        {
            var result = await _tableServices.AddTable(dto);
            return CreateResponse(result);
        }
        [HttpPut]
        public async Task<IActionResult> UpdateTable(UpdateTableDto dto)
        {
            var result = await _tableServices.UpdateTable(dto);
            return CreateResponse(result);
        }
        [HttpPut]
        public async Task<IActionResult> UpdateTableStatusById(int id)
        {
            var result = await _tableServices.UpdateTableStatusById(id);
            return CreateResponse(result);
        }
        [HttpPut]
        public async Task<IActionResult> UpdateTableStatusByTableNumber(int number)
        {
            var result = await _tableServices.UpdateTableStatusByTableNumber(number);
            return CreateResponse(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTable(int id)
        {
            var result = await _tableServices.DeleteTable(id);
            return CreateResponse(result);
        }
    }
}
