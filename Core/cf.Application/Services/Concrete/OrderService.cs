using AutoMapper;
using cf.Application.DTOs.OrderDtos;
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
    public class OrderService : IOrderServices
    {
        private readonly IGenericRepository<Order> _orderRepository;
        private readonly IOrderRepository _orderRepository2;
        private readonly IGenericRepository<Table> _tableRepository;
        private readonly IGenericRepository<OrderItem> _orderItemRepository;
        private readonly IResponseFactory _responseFactory;
        private readonly IMapper _mapper;
        private readonly IValidator<CreateOrderDto> _createOrderValidator;
        private readonly IValidator<UpdateOrderDto> _updateOrderValidator;
        private readonly IGenericRepository<MenuItem> _menuItemRepository;

        public OrderService(IGenericRepository<Order> orderRepository,
            IGenericRepository<OrderItem> orderItemRepository,
            IResponseFactory responseFactory,
            IMapper mapper,
            IValidator<CreateOrderDto> createOrderValidator,
            IValidator<UpdateOrderDto> updateOrderValidator,
            IOrderRepository orderRepository2,
            IGenericRepository<MenuItem> menuItemRepository,
            IGenericRepository<Table> tableRepository)
        {
            _orderRepository = orderRepository;
            _responseFactory = responseFactory;
            _mapper = mapper;
            _createOrderValidator = createOrderValidator;
            _updateOrderValidator = updateOrderValidator;
            _orderItemRepository = orderItemRepository;
            _orderRepository2 = orderRepository2;
            _menuItemRepository = menuItemRepository;
            _tableRepository = tableRepository;
        }

        public async Task<ResponseDto> AddOrder(CreateOrderDto dto)
        {
            try
            {
                var validate = await _createOrderValidator.ValidateAsync(dto);
                if (!validate.IsValid)
                {
                    return _responseFactory.FailValidation(validate);
                }
                var result = _mapper.Map<Order>(dto);
                result.Status = OrderStatus.Hazirlanir;
                result.CreatedAt = DateTime.Now;
                decimal totalPrice = 0;
                foreach (var item in result.OrderItems)
                {
                    item.MenuItem = await _menuItemRepository.GetByIdAsync(item.MenuItemId);
                    item.Price = item.MenuItem.Price * item.Quantity;
                    totalPrice += item.Price;
                }
                result.TotalPrice = totalPrice;
                await _orderRepository.AddAsync(result);
                var table = await _tableRepository.GetByIdAsync(dto.TableId);
                if (table == null)
                {
                    return _responseFactory.FailNotFound("Masa tapilmadi");
                }
                table.IsActive = false;
                await _tableRepository.UpdateAsync(table);
                return _responseFactory.Success("Order elave edildi");
            }
            catch (Exception)
            {
                return _responseFactory.Fail();
            }
        }

        public async Task<ResponseDto> DeleteOrder(int id)
        {
            try
            {
                var values = await _orderRepository.GetByIdAsync(id);
                if (values == null)
                {
                    return _responseFactory.FailNotFound("Order tapilmadi");
                }
                await _orderRepository.DeleteAsync(values);
                return _responseFactory.Success("Order silindi");
            }
            catch (Exception)
            {
                return _responseFactory.Fail();
            }
        }
        public async Task<ResponseDto> UpdateOrder(UpdateOrderDto dto)
        {
            try
            {
                var validate = await _updateOrderValidator.ValidateAsync(dto);
                if (!validate.IsValid)
                {
                    return _responseFactory.FailValidation(validate);
                }
                var checkOrder = await _orderRepository.GetByIdAsync(dto.Id);
                if (checkOrder == null)
                {
                    return _responseFactory.FailNotFound("Order tapilmadi");
                }
                var result = _mapper.Map(dto, checkOrder);

                result.UpdateAt = DateTime.Now;
                decimal totalPrice = 0;
                foreach (var item in result.OrderItems)
                {
                    item.MenuItem = await _menuItemRepository.GetByIdAsync(item.MenuItemId);
                    item.Price = item.MenuItem.Price * item.Quantity;
                    totalPrice += item.Price;
                }
                result.TotalPrice = totalPrice;
                await _orderRepository.UpdateAsync(result);
                return _responseFactory.Success();

            }
            catch (Exception)
            {
                return _responseFactory.Fail();
            }
        }

        public async Task<ResponseDto<List<ResultOrderDto>>> GetAllOrders()
        {
            try
            {
                var values = await _orderRepository.GetAllAsync();
                var val = await _orderItemRepository.GetAllAsync();
                if (values.Count == 0)
                {
                    return _responseFactory.FailListNotFound<ResultOrderDto>();
                }
                var respons = _mapper.Map<List<ResultOrderDto>>(values);
                return _responseFactory.SuccessList<ResultOrderDto>(respons);
            }
            catch (Exception)
            {
                return _responseFactory.FailList<ResultOrderDto>();
            }
        }

        public async Task<ResponseDto<DetailOrderDto>> GetByIdOreder(int id)
        {
            try
            {
                var values = await _orderRepository.GetByIdAsync(id);
                if (values == null)
                {
                    return _responseFactory.Fail<DetailOrderDto>("Ordet tapilmadi");
                }
                var respons = _mapper.Map<DetailOrderDto>(values);
                return _responseFactory.Success<DetailOrderDto>(respons);
            }
            catch (Exception)
            {

                return _responseFactory.Fail<DetailOrderDto>();
            }
        }

        public async Task<ResponseDto<List<ResultOrderDto>>> GetAllOrdersWithDetail()
        {
            try
            {
                var orderdb = await _orderRepository2.GetAllOrderWithDetailAsync();
                if (orderdb.Count == 0)
                {
                    return _responseFactory.FailListNotFound<ResultOrderDto>();
                }
                var result = _mapper.Map<List<ResultOrderDto>>(orderdb);
                return _responseFactory.SuccessList<ResultOrderDto>(result);
            }
            catch (Exception)
            {

                return _responseFactory.FailList<ResultOrderDto>();
            }
        }

        public async Task<ResponseDto<DetailOrderDto>> GetByIdOrderWithDetail(int orderID)
        {
            try
            {
                var value = await _orderRepository2.GetByIdOrderWithDetailAsync(orderID);
                if (value == null)
                {
                    return _responseFactory.FailNotFound<DetailOrderDto>("Melumat tapilmadi");
                }
                var result = _mapper.Map<DetailOrderDto>(value);
                return _responseFactory.Success<DetailOrderDto>(result);
            }
            catch (Exception)
            {

                return _responseFactory.Fail<DetailOrderDto>();
            }
        }

        public async Task<ResponseDto> UpdateOrderStatusHazir(int orderId)
        {
            try
            {
                var checkOrder = await _orderRepository.GetByIdAsync(orderId);
                if (checkOrder == null)
                {
                    return _responseFactory.FailNotFound("Order tapilmadi");
                }
                checkOrder.Status = OrderStatus.Hazir;
                await _orderRepository.UpdateAsync(checkOrder);
                return _responseFactory.Success("Verilmis sifaris hazirdir");

            }
            catch (Exception)
            {
                return _responseFactory.Fail();
            }
        }

        public async Task<ResponseDto> UpdateOrderStatusTesliEdildi(int orderId)
        {
            try
            {
                var checkOrder = await _orderRepository.GetByIdAsync(orderId);
                if (checkOrder == null)
                {
                    return _responseFactory.FailNotFound("Order tapilmadi");
                }
                checkOrder.Status = OrderStatus.TeslimEdildi;
                await _orderRepository.UpdateAsync(checkOrder);
                return _responseFactory.Success("Verilmis sifaris musteriye teslim edildi");

            }
            catch (Exception)
            {
                return _responseFactory.Fail();
            }
        }

        public async Task<ResponseDto> UpdateOrderStatusLeqvEdildi(int orderId)
        {
            try
            {
                var checkOrder = await _orderRepository.GetByIdAsync(orderId);
                if (checkOrder == null)
                {
                    return _responseFactory.FailNotFound("Order tapilmadi");
                }
                checkOrder.Status = OrderStatus.LeqvEdildi;
                await _orderRepository.UpdateAsync(checkOrder);
                return _responseFactory.Success("Verilmis sifaris musteri terefinden leqv edildi");

            }
            catch (Exception)
            {
                return _responseFactory.Fail();
            }
        }

        public async Task<ResponseDto> AddOrderItemByOrderId(AddOrderItemByOrderDto dto)
        {
            try
            {
                var order = await _orderRepository.GetByIdAsync(dto.OrderId);
                var orderitem = await _orderItemRepository.GetAllAsync();
                var menuItem = await _menuItemRepository.GetAllAsync();
                if (order == null)
                {
                    return _responseFactory.FailNotFound("Order tapilmadi");
                }
                var result = _mapper.Map<OrderItem>(dto.OrderItem);

                order.OrderItems.Add(result);
                await _orderRepository.UpdateAsync(order);
                return _responseFactory.Success();

            }
            catch (Exception)
            {
                return _responseFactory.Fail();
            }
        }

        public async Task<ResponseDto> UpdateOrderStatusOdenildi(int orderId)
        {
            try
            {
                var checkOrder = await _orderRepository.GetByIdAsync(orderId);
                if (checkOrder == null)
                {
                    return _responseFactory.FailNotFound("Order tapilmadi");
                }
                checkOrder.Status = OrderStatus.Odenildi;
                await _orderRepository.UpdateAsync(checkOrder);
                return _responseFactory.Success("Verilmis sifarisin mebleqi musteri terefinden odenildi");

            }
            catch (Exception)
            {
                return _responseFactory.Fail();
            }
        }
    }
}
