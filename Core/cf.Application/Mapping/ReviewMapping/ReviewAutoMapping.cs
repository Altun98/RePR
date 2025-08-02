using AutoMapper;
using cf.Application.DTOs.ReviewDtos;
using cf.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cf.Application.Mapping.ReviewMapping
{
    public class ReviewAutoMapping:Profile
    {
        public ReviewAutoMapping()
        {
            CreateMap<Review,CreateReviewDto>().ReverseMap();
            CreateMap<Review,UpdateReviewDto>().ReverseMap();
            CreateMap<Review,ResultReviewDto>().ReverseMap();
            CreateMap<Review,DetailReviewDto>().ReverseMap();
        }
    }
}
