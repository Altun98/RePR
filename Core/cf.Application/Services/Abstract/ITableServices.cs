using cf.Application.DTOs.CategoryDtos;
using cf.Application.DTOs.ResponseDtos;
using cf.Application.DTOs.ResponseDtos.DeleteResponseDto;
using cf.Application.DTOs.TableDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cf.Application.Services.Abstract
{
    public interface ITableServices
    {
        Task<ResponseDto<List<ResultTableDto>>> GetAllTables();
        Task<ResponseDto<List<ResultTableDto>>> GetAllActiveTables();
        Task<ResponseDto<DetailTableDto>> GetByIdTable(int id);
        Task<ResponseDto<List<DetailTableDto>>> GetByTableCode(string tableCode);
        Task<ResponseDto<DetailTableDto>> GetByTableNumber(int tableNumber);
        Task<ResponseDto> AddTable(CreateTableDto dto);
        Task<ResponseDto> UpdateTable(UpdateTableDto dto);
        Task<ResponseDto> DeleteTable(int id);
        Task<ResponseDto> UpdateTableStatusById(int id);
        Task<ResponseDto> UpdateTableStatusByTableNumber(int tableNumber);
    }
}
