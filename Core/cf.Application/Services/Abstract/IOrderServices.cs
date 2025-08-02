using cf.Application.DTOs.OrderDtos;
using cf.Application.DTOs.OrderItemDtos;
using cf.Application.DTOs.ResponseDtos;
using cf.Application.DTOs.ResponseDtos.DeleteResponseDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cf.Application.Services.Abstract
{
    public interface IOrderServices
    {
        Task<ResponseDto<List<ResultOrderDto>>> GetAllOrders();
        Task<ResponseDto<DetailOrderDto>> GetByIdOreder(int id);
        Task<ResponseDto> AddOrder(CreateOrderDto dto);
        Task<ResponseDto> UpdateOrder(UpdateOrderDto dto);
        Task<ResponseDto> DeleteOrder(int id);
        Task<ResponseDto<List<ResultOrderDto>>> GetAllOrdersWithDetail();
        Task<ResponseDto<DetailOrderDto>> GetByIdOrderWithDetail(int orderID);
        Task<ResponseDto> UpdateOrderStatusHazir(int orderId);
        Task<ResponseDto> UpdateOrderStatusTesliEdildi(int orderId);
        Task<ResponseDto> UpdateOrderStatusLeqvEdildi(int orderId);
        Task<ResponseDto> UpdateOrderStatusOdenildi(int orderId);
        Task<ResponseDto> AddOrderItemByOrderId(AddOrderItemByOrderDto dto);

    }
}
