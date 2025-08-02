//using AutoMapper;
//using cf.Application.DTOs.OrderItemDtos;
//using cf.Application.DTOs.ResponseDtos;
//using cf.Application.Services.Abstract;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;
//using System.Threading.Tasks;

//namespace cf.WebAPI.Controllers
//{
//    [Route("api/[controller]/[action]")]
//    [ApiController]
//    public class OrderItemsController : BaseController
//    {
//        private readonly IOrderItemServices _orderItemServices;
//        private readonly IMapper _mapper;

//        public OrderItemsController(IOrderItemServices orderItemServices, IMapper mapper)
//        {
//            _orderItemServices = orderItemServices;
//            _mapper = mapper;
//        }
//        [HttpGet]
//        public async Task<IActionResult> GetAllOrderItems()
//        {
//            var result = await _orderItemServices.GetAllOrderItems();
//            return CreateResponse(result);
//        }
//        [HttpGet]
//        public async Task<IActionResult> GetByIdOrderItem(int id)
//        {
//            var result = await _orderItemServices.GetOrderItemById(id);
//            return CreateResponse(result);
//        }
//        [HttpPost]
//        public async Task<IActionResult> AddOrderItem(CreateOrderItemDto dto)
//        {
//            var result = await _orderItemServices.AddOrderItem(dto);
//            return CreateResponse(result);
//        }
//        [HttpPut]
//        public async Task<IActionResult> UpdateOrderItem(UpdateOrderItemDto dto)
//        {
//            var result = await _orderItemServices.UpdateOrderItem(dto);
//            return CreateResponse(result);
//        }
//        [HttpDelete]
//        public async Task<IActionResult> DeleteOrderItem(int id)
//        {
//            var result = await _orderItemServices.DeleteOrderItem(id);
//            return CreateResponse(result);
//        }
//    }
//}

