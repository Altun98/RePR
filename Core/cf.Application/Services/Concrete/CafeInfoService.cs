using AutoMapper;
using cf.Application.DTOs.CafeInfo;
using cf.Application.DTOs.CafeInfoDtos;
using cf.Application.DTOs.ResponseDtos;
using cf.Application.DTOs.ResponseDtos.DeleteResponseDto;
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
    public class CafeInfoService : ICafeInfoServices
    {
        private readonly IGenericRepository<CafeInfo> _cafeInfoRepository;
        private readonly IMapper _mapper;
        private readonly IValidator<CreateCafeInfoDto> _createCafeInfoValidator;
        private readonly IValidator<UpdateCafeInfoDto> _updateCafeInfoValidator;
        private readonly IResponseFactory _responseFactory;

        public CafeInfoService(IGenericRepository<CafeInfo> cafeInfoRepository,
            IMapper mapper,
            IValidator<CreateCafeInfoDto> createCafeInfoValidator,
            IValidator<UpdateCafeInfoDto> updateCafeInfoValidator,
            IResponseFactory responseFactory)
        {
            _cafeInfoRepository = cafeInfoRepository;
            _mapper = mapper;
            _createCafeInfoValidator = createCafeInfoValidator;
            _updateCafeInfoValidator = updateCafeInfoValidator;
            _responseFactory = responseFactory;
        }

        public async Task<ResponseDto> AddCafeInfo(CreateCafeInfoDto dto)
        {
            try
            {
                var validator = await _createCafeInfoValidator.ValidateAsync(dto);
                if (!validator.IsValid)
                    return _responseFactory.FailValidation(validator);
                var result = _mapper.Map<CafeInfo>(dto);
                await _cafeInfoRepository.AddAsync(result);
                return _responseFactory.Success("Kafenin melumatlari elave edildi");
            }
            catch (Exception) { return _responseFactory.Fail(); }
        }

        public async Task<ResponseDto> DeleteCafeInfo(int id)
        {
            try
            {
                var result = await _cafeInfoRepository.GetByIdAsync(id);
                if (result == null)
                    return _responseFactory.FailNotFound("ID -ye mexsus cafe yoxdur");
                await _cafeInfoRepository.DeleteAsync(result);
                return _responseFactory.Success("Cafenin melumatlari silindi");
            }
            catch (Exception) { return _responseFactory.Fail(); }
        }

        public async Task<ResponseDto<List<ResultCafeInfoDto>>> GetAllCafeInfo()
        {
            try
            {
                var values = await _cafeInfoRepository.GetAllAsync();
                if (values.Count == 0) 
                    return _responseFactory.FailListNotFound<ResultCafeInfoDto>();                
                var respon = _mapper.Map<List<ResultCafeInfoDto>>(values);
                return _responseFactory.SuccessList<ResultCafeInfoDto>(respon);
            }
            catch (Exception) { return _responseFactory.FailList<ResultCafeInfoDto>(); }
        }

        public async Task<ResponseDto<DetailCafeInfoDto>> GetByIdCafeInfo(int id)
        {
            try
            {
                var value = await _cafeInfoRepository.GetByIdAsync(id);
                if (value == null) { return _responseFactory.FailNotFound<DetailCafeInfoDto>("ID-ye mexsus cafe yoxdur"); }
                var respons = _mapper.Map<DetailCafeInfoDto>(value);
                return _responseFactory.Success<DetailCafeInfoDto>(respons);
            }
            catch (Exception) { return _responseFactory.Fail<DetailCafeInfoDto>(); }
        }

        public async Task<ResponseDto> UpdateCafeInfo(UpdateCafeInfoDto dto)
        {
            try
            {
                var validation = await _updateCafeInfoValidator.ValidateAsync(dto);
                if (!validation.IsValid) { return _responseFactory.FailValidation(validation); }
                var value = await _cafeInfoRepository.GetByIdAsync(dto.Id);
                if (value == null) { return _responseFactory.FailNotFound("ID-ye mexsus duzelis edilecek Cafe yoxdur"); }
                var respons = _mapper.Map(dto, value);
                await _cafeInfoRepository.UpdateAsync(respons);
                return _responseFactory.Success("Cafenin melumatlari uqurla yenilendi");
            }
            catch (Exception) { return _responseFactory.Fail(); }
        }
    }
}
