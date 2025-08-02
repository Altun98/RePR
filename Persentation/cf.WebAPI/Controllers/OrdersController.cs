using AutoMapper;
using cf.Application.DTOs.OrderDtos;
using cf.Application.DTOs.ResponseDtos;
using cf.Application.Services.Abstract;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace cf.WebAPI.Controllers
{
    [Route("api/[controller]/[action]")]
    [Authorize(Roles = "admin,employe")]
    [ApiController]
    public class OrdersController : BaseController
    {
        private readonly IOrderServices _orderServices;
        public OrdersController(IOrderServices orderServices)
        {

            _orderServices = orderServices;
        }
        [HttpGet]
    
        public async Task<IActionResult> GetAllOrders()
        {
            var result = await _orderServices.GetAllOrders();
            return CreateResponse(result);
        }
        [Authorize(Roles = "admin")]
        [HttpGet]
        public async Task<IActionResult> GetByIdOrder([FromQuery] int id)
        {
            var result = await _orderServices.GetByIdOreder(id);
            return CreateResponse(result);
        }
        [HttpGet]
        public async Task<IActionResult> GetAllOrderWithDetail()
        {
            var result = await _orderServices.GetAllOrdersWithDetail();
            return CreateResponse(result);
        }
        [HttpGet]
        public async Task<IActionResult> GetByIdOrderWithDetail(int orderID)
        {
            var result = await _orderServices.GetByIdOrderWithDetail(orderID);
            return CreateResponse(result);
        }
        [HttpPost]
        public async Task<IActionResult> AddOrder(CreateOrderDto dto)
        {
            var result = await _orderServices.AddOrder(dto);
            return CreateResponse(result);
        }
        [HttpPut]
        public async Task<IActionResult> UpdateOrder(UpdateOrderDto dto)
        {
            var result = await _orderServices.UpdateOrder(dto);
            return CreateResponse(result);
        }
        [HttpPut]
        public async Task<IActionResult> UpdateOrderStatusHazir(int orderId)
        {
            var result = await _orderServices.UpdateOrderStatusHazir(orderId);
            return CreateResponse(result);
        }
        [HttpPut]
        public async Task<IActionResult> UpdateOrderStatusLeqvEdildi(int orderId)
        {
            var result = await _orderServices.UpdateOrderStatusLeqvEdildi(orderId);
            return CreateResponse(result);
        }
        [HttpPut]
        public async Task<IActionResult> UpdateOrderStatusTesliEdildi(int orderId)
        {
            var result = await _orderServices.UpdateOrderStatusTesliEdildi(orderId);
            return CreateResponse(result);
        }
        [HttpPut]
        public async Task<IActionResult> AddOrderItemByOrderId(AddOrderItemByOrderDto dto)
        {
            var result = await _orderServices.AddOrderItemByOrderId(dto);
            return CreateResponse(result);
        }
        [HttpPut]
        public async Task<IActionResult> UpdateOrderStatusOdenildi(int orderId)
        {
            var result = await _orderServices.UpdateOrderStatusOdenildi(orderId);
            return CreateResponse(result);
        }
        [HttpDelete]
        public async Task<IActionResult> DeleteOrder([FromQuery] int id)
        {
            var result = await _orderServices.DeleteOrder(id);
            return CreateResponse(result);
        }
    }
}
