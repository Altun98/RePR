using AutoMapper;
using cf.Application.DTOs.OrderItemDtos;
using cf.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cf.Application.Mapping.OrderItemMapping
{
    public class OrderItemAutoMapping:Profile
    {
        public OrderItemAutoMapping()
        {
            CreateMap<OrderItem,CreateOrderItemDto>().ReverseMap();
            CreateMap<OrderItem,UpdateOrderItemDto>().ReverseMap();
            CreateMap<OrderItem,ResultOrderItemDto>().ReverseMap();
            CreateMap<OrderItem,DetailOrderItemDto>().ReverseMap();
        }
    }
}
