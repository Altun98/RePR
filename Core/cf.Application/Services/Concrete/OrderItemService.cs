using AutoMapper;
using cf.Application.DTOs.OrderItemDtos;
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
    public class OrderItemService : IOrderItemServices
    {

        private readonly IGenericRepository<OrderItem> _oerderItemRepository;
        private readonly IResponseFactory _responseFactory;
        private readonly IMapper _mapper;
        private readonly IValidator<CreateOrderItemDto> _createOrderItemValidator;
        private readonly IValidator<UpdateOrderItemDto> _updateOrderItemValidator;

        public OrderItemService(IGenericRepository<OrderItem> oerderItemRepository,
            IResponseFactory responseFactory,
            IMapper mapper,
            IValidator<CreateOrderItemDto> createOrderItemValidator,
            IValidator<UpdateOrderItemDto> updateOrderItemValidator)
        {
            _oerderItemRepository = oerderItemRepository;
            _responseFactory = responseFactory;
            _mapper = mapper;
            _createOrderItemValidator = createOrderItemValidator;
            _updateOrderItemValidator = updateOrderItemValidator;
        }

        public async Task<ResponseDto> AddOrderItem(CreateOrderItemDto dto)
        {
            try
            {
                var validate = await _createOrderItemValidator.ValidateAsync(dto);
                if (!validate.IsValid)
                {
                    return _responseFactory.FailValidation(validate);
                }
                var value = _mapper.Map<OrderItem>(dto);
                await _oerderItemRepository.AddAsync(value);
                return _responseFactory.Success("Yeni sifaris elave edildi");
            }
            catch (Exception)
            {
                return _responseFactory.Fail();
            }
        }

        public async Task<ResponseDto> DeleteOrderItem(int id)
        {
            // eger bir  sifarisin birden cox OrderItemi varsa onda sadece OrderItemi silecek 
            // lakin bir sifarisin sadece bir  OrderItemi varsa  onda her ikisini silecek
            try
            {
                var checkOrderItem = await _oerderItemRepository.GetByIdAsync(id);
                if (checkOrderItem==null)
                {
                    return _responseFactory.FailNotFound("Menu Item movcud deyil");
                }

                await _oerderItemRepository.DeleteAsync(checkOrderItem);
                return _responseFactory.Success("Order item silindi");
            }
            catch (Exception)
            {
                return _responseFactory.Fail();
            }
        }

        public async Task<ResponseDto<List<ResultOrderItemDto>>> GetAllOrderItems()
        {
            try
            {
                var result = await _oerderItemRepository.GetAllAsync();
                if (result.Count == 0)
                {
                    return _responseFactory.FailListNotFound<ResultOrderItemDto>();
                }
                var values = _mapper.Map<List<ResultOrderItemDto>>(result);
                return _responseFactory.SuccessList<ResultOrderItemDto>(values);

            }
            catch (Exception)
            {
                return _responseFactory.FailList<ResultOrderItemDto>();
            }
        }

        public async Task<ResponseDto<DetailOrderItemDto>> GetOrderItemById(int id)
        {
            try
            {
                var value = await _oerderItemRepository.GetByIdAsync(id);
                if (value == null)
                {
                    return _responseFactory.FailNotFound<DetailOrderItemDto>();
                }
                var result = _mapper.Map<DetailOrderItemDto>(value);
                return _responseFactory.Success<DetailOrderItemDto>(result);
            }
            catch (Exception)
            {

                return _responseFactory.Fail<DetailOrderItemDto>();
            }
        }

        public async Task<ResponseDto> UpdateOrderItem(UpdateOrderItemDto dto)
        {
            try
            {
                var validate = await _updateOrderItemValidator.ValidateAsync(dto);
                if (!validate.IsValid)
                {
                    return _responseFactory.FailValidation(validate);
                }
                var checkOrderItem = await _oerderItemRepository.GetByIdAsync(dto.Id);
                if (checkOrderItem == null)
                {
                    return _responseFactory.FailNotFound("Order Item movcud deyil");
                }
                var result = _mapper.Map(dto, checkOrderItem);
                await _oerderItemRepository.UpdateAsync(result);
                return _responseFactory.Success("Order item uzerinde duzelis edildi");
            }
            catch (Exception)
            {
                return _responseFactory.Fail();
            }
        }
    }
}
