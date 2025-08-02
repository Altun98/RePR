using AutoMapper;
using cf.Application.DTOs.CafeInfo;
using cf.Application.DTOs.CafeInfoDtos;
using cf.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cf.Application.Mapping.CafeInfoMapping
{
    public class CafeInfoAutoMapping : Profile
    {
        public CafeInfoAutoMapping()
        {
            CreateMap<CafeInfo, CreateCafeInfoDto>().ReverseMap();
            CreateMap<CafeInfo, UpdateCafeInfoDto>().ReverseMap();
            CreateMap<CafeInfo, ResultCafeInfoDto>().ReverseMap();
            CreateMap<CafeInfo, DetailCafeInfoDto>().ReverseMap();
        }
    }
}
