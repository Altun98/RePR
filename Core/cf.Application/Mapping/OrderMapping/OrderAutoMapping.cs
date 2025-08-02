using AutoMapper;
using cf.Application.DTOs.OrderDtos;
using cf.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cf.Application.Mapping.OrderMapping
{
    public class OrderAutoMapping : Profile
    {
        public OrderAutoMapping()
        {
            CreateMap<Order, CreateOrderDto>().ReverseMap();
            CreateMap<Order, UpdateOrderDto>().ReverseMap();
            CreateMap<Order, ResultOrderDto>().ReverseMap();
            CreateMap<Order, DetailOrderDto>().ReverseMap();
            CreateMap<Order, AddOrderItemByOrderDto>().ReverseMap();
        }
    }
}
