using cf.Application.DTOs.ResponseDtos;
using cf.Application.DTOs.ResponseDtos.DeleteResponseDto;
using cf.Application.DTOs.ReviewDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cf.Application.Services.Abstract
{
    public interface IReviewServices
    {
        Task<ResponseDto> AddReview(CreateReviewDto dto);

        Task<ResponseDto> UpdateReview(UpdateReviewDto dto);
        Task<ResponseDto> DeleteReview(int id);

        Task<ResponseDto<List<ResultReviewDto>>> GetAllReviews();
        Task<ResponseDto<DetailReviewDto>> GetReviewById(int id);
       // Task<ResponseDto<List<ResultReviewDto>>> GetAllReviewsByUser(string userId);

    }
}
