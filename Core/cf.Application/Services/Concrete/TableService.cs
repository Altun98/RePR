using AutoMapper;
using cf.Application.DTOs.ResponseDtos;
using cf.Application.DTOs.ResponseDtos.DeleteResponseDto;
using cf.Application.DTOs.TableDtos;
using cf.Application.Interfaces;
using cf.Application.Services.Abstract;
using cf.Domain.Entities;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cf.Application.Services.Concrete
{
    public class TableService : ITableServices
    {
        private readonly IGenericRepository<Table> _tableRepository;
        private readonly IMapper _mapper;
        private readonly IValidator<CreateTableDto> _createTableValidator;
        private readonly IValidator<UpdateTableDto> _updateTableValidator;
        private readonly IResponseFactory _responseFactory;
        private readonly ITableRepository _repository;
      
        public TableService(IGenericRepository<Table> tableRepository,
            IMapper mapper, IValidator<CreateTableDto> createTableValidator,
            IValidator<UpdateTableDto> updateTableValidator,
            IResponseFactory responseFactory, ITableRepository repository)
        {
            _tableRepository = tableRepository;
            _mapper = mapper;
            _createTableValidator = createTableValidator;
            _updateTableValidator = updateTableValidator;
            _responseFactory = responseFactory;
            _repository = repository;           
        }

        public async Task<ResponseDto> AddTable(CreateTableDto dto)
        {
            try
            {
                var validate = await _createTableValidator.ValidateAsync(dto);
                if (!validate.IsValid)
                {
                    return _responseFactory.FailValidation(validate);
                }
                var control = await _repository.GetByTableNumberAsync(dto.TableNumber);
                if (control == null)
                {
                    var value = _mapper.Map<Table>(dto);
                    await _tableRepository.AddAsync(value);
                    return _responseFactory.Success("Elave edildi");
                }
                return _responseFactory.DuplicateFail();
            }
            catch (Exception)
            {
                return _responseFactory.Fail();
            }
        }

        public async Task<ResponseDto> DeleteTable(int id)
        {
            try
            {
                var value = await _tableRepository.GetByIdAsync(id);
                if (value == null)
                {
                    return _responseFactory.FailNotFound();
                }
                await _tableRepository.DeleteAsync(value);
                return _responseFactory.Success("masa silindi");
            }
            catch (Exception)
            {
                return _responseFactory.Fail();
            }
        }

        public async Task<ResponseDto> UpdateTableStatusByTableNumber(int tableNumber)
        {
            try
            {
                var value = await _repository.GetByTableNumberAsync(tableNumber);
                if (value == null)
                {
                    return _responseFactory.FailNotFound("duzelis etmek istediyiniz masa movcud deyil");
                }
                value.IsActive = !value.IsActive;
                await _tableRepository.UpdateAsync(value);
                return _responseFactory.Success("Secilmis masanin melumatlari yenilendi");
            }
            catch (Exception)
            {
                return _responseFactory.Fail();
            }
        }

        public async Task<ResponseDto<List<ResultTableDto>>> GetAllActiveTables()
        {
            try
            {
                var values = await _repository.GetAllActiveTablesAsync();
                if (values.Count == 0)
                {
                    return _responseFactory.FailListNotFound<ResultTableDto>();
                }
                var result = _mapper.Map<List<ResultTableDto>>(values);
                return _responseFactory.SuccessList<ResultTableDto>(result);
            }
            catch (Exception)
            {
                return _responseFactory.FailList<ResultTableDto>();
            }
        }

        public async Task<ResponseDto<List<ResultTableDto>>> GetAllTables()
        {
            try
            {
                var values = await _tableRepository.GetAllAsync();
                if (values.Count == 0)
                {
                    return _responseFactory.FailListNotFound<ResultTableDto>("Masa yoxdur");
                }
                var result = _mapper.Map<List<ResultTableDto>>(values);
                return _responseFactory.SuccessList<ResultTableDto>(result);
            }
            catch (Exception)
            {
                return _responseFactory.FailList<ResultTableDto>();
            }
        }

        public async Task<ResponseDto<DetailTableDto>> GetByIdTable(int id)
        {
            try
            {
                var value = await _tableRepository.GetByIdAsync(id);
                if (value == null)
                {
                    return _responseFactory.FailNotFound<DetailTableDto>("Masa tapilmadi");
                }
                var result = _mapper.Map<DetailTableDto>(value);
                return _responseFactory.Success<DetailTableDto>(result);
            }
            catch (Exception)
            {
                return _responseFactory.Fail<DetailTableDto>();
            }
        }

        public async Task<ResponseDto<List<DetailTableDto>>> GetByTableCode(string tableCode)
        {
            try
            {
                var values = await _repository.GetByTableCodesAsync(tableCode);
                if (values.Count == 0)
                {
                    return _responseFactory.FailListNotFound<DetailTableDto>();
                }
                var result = _mapper.Map<List<DetailTableDto>>(values);
                return _responseFactory.SuccessList<DetailTableDto>(result);
            }
            catch (Exception)
            {
                return _responseFactory.FailList<DetailTableDto>();
            }
        }

        public async Task<ResponseDto<DetailTableDto>> GetByTableNumber(int tableNumber)
        {
            try
            {
                var value = await _repository.GetByTableNumberAsync(tableNumber);
                if (value == null)
                {
                    return _responseFactory.FailNotFound<DetailTableDto>();
                }
                var result = _mapper.Map<DetailTableDto>(value);
                return _responseFactory.Success<DetailTableDto>(result);
            }
            catch (Exception)
            {
                return _responseFactory.Fail<DetailTableDto>();
            }
        }

        public async Task<ResponseDto> UpdateTable(UpdateTableDto dto)
        {
            try
            {
                var validate = await _updateTableValidator.ValidateAsync(dto);
                if (!validate.IsValid)
                {
                    return _responseFactory.FailValidation(validate);
                }
                var value = await _tableRepository.GetByIdAsync(dto.Id);
                if (value == null)
                {
                    return _responseFactory.FailNotFound("duzelis etmek istediyiniz masa movcud deyil");
                }
                var map = _mapper.Map(dto, value);
                await _tableRepository.UpdateAsync(map);
                return _responseFactory.Success("Secilmis masanin melumatlari yenilendi");
            }
            catch (Exception)
            {
                return _responseFactory.Fail();
            }
        }

        public async Task<ResponseDto> UpdateTableStatusById(int id)
        {
            try
            {

                var value = await _tableRepository.GetByIdAsync(id);
                if (value == null)
                {
                    return _responseFactory.FailNotFound("duzelis etmek istediyiniz masa movcud deyil");
                }
                value.IsActive = !value.IsActive;
                await _tableRepository.UpdateAsync(value);
                return _responseFactory.Success("Secilmis masanin melumatlari yenilendi");
            }
            catch (Exception)
            {
                return _responseFactory.Fail();
            }
        }
    }
}
