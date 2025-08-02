using AutoMapper;
using cf.Application.DTOs.TableDtos;
using cf.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cf.Application.Mapping.TableMapping
{
    public class TableAutoMapping : Profile
    {
        public TableAutoMapping()
        {
            CreateMap<Table, CreateTableDto>().ReverseMap();
            CreateMap<Table, UpdateTableDto>().ReverseMap();
            CreateMap<Table, DetailTableDto>().ReverseMap();
            CreateMap<Table, ResultTableDto>().ReverseMap();
        }
    }
}
