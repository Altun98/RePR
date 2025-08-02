using AutoMapper;
using cf.Application.DTOs.UserDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cf.Application.Mapping.UserMapping
{
    public class UserAutoMapping : Profile
    {
        public UserAutoMapping()
        {
           // CreateMap<AppIdentityUser, RegisterDto>().ReverseMap();
        }
    }
}
