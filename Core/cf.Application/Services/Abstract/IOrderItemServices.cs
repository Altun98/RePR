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
    public interface IOrderItemServices
    {
        Task<ResponseDto<List<ResultOrderItemDto>>> GetAllOrderItems();
        Task<ResponseDto<DetailOrderItemDto>> GetOrderItemById(int id);
        Task<ResponseDto> AddOrderItem(CreateOrderItemDto dto);
        Task<ResponseDto> UpdateOrderItem(UpdateOrderItemDto dto);
        Task<ResponseDto> DeleteOrderItem(int id);

    }
}
