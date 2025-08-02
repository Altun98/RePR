using AutoMapper;
using cf.Application.DTOs.ResponseDtos;
using cf.Application.DTOs.ResponseDtos.DeleteResponseDto;
using cf.Application.DTOs.ReviewDtos;
using cf.Application.Interfaces;
using cf.Application.Services.Abstract;
using cf.Domain.Entities;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cf.Application.Services.Concrete
{
    public class ReviewService : IReviewServices
    {
        private readonly IGenericRepository<Review> _reviewRepository;
        private readonly IMapper _mapper;
        private readonly IValidator<CreateReviewDto> _createReviewValidator;
        private readonly IValidator<UpdateReviewDto> _updateReviewValidator;
        private readonly IResponseFactory _responseFactory;
        public ReviewService(IGenericRepository<Review> reviewRepository,
            IMapper mapper,
            IValidator<CreateReviewDto> createReviewValidator,
            IValidator<UpdateReviewDto> updateReviewValidator,
            IResponseFactory responseFactory)
        {
            _responseFactory = responseFactory;
            _mapper = mapper;
            _createReviewValidator = createReviewValidator;
            _updateReviewValidator = updateReviewValidator;
            _reviewRepository = reviewRepository;
        }

        public async Task<ResponseDto> AddReview(CreateReviewDto dto)
        {
            try
            {
                var validator = await _createReviewValidator.ValidateAsync(dto);
                if (!validator.IsValid) { return _responseFactory.FailValidation(validator); }
                var result = _mapper.Map<Review>(dto);
                await _reviewRepository.AddAsync(result);
                return _responseFactory.Success("Comment uqurla elave edildi");
            }
            catch (Exception) { return _responseFactory.Fail(); }
        }

        public async Task<ResponseDto> DeleteReview(int id)
        {
            try
            {
                var value = await _reviewRepository.GetByIdAsync(id);
                if (value == null) { return _responseFactory.FailNotFound(); }
                await _reviewRepository.DeleteAsync(value);
                return _responseFactory.Success("Komment uqurla silindi");
            }
            catch (Exception) { return _responseFactory.Fail(); }
        }

        public async Task<ResponseDto<List<ResultReviewDto>>> GetAllReviews()
        {
            try
            {
                var result = await _reviewRepository.GetAllAsync();
                if (result == null) { return _responseFactory.FailListNotFound<ResultReviewDto>(); }
                var values = _mapper.Map<List<ResultReviewDto>>(result);
                return _responseFactory.SuccessList<ResultReviewDto>(values);
            }
            catch (Exception) { return _responseFactory.FailList<ResultReviewDto>(); }
        }



        public async Task<ResponseDto<DetailReviewDto>> GetReviewById(int id)
        {
            try
            {
                var value = await _reviewRepository.GetByIdAsync(id);
                if (value == null) { return _responseFactory.FailNotFound<DetailReviewDto>(); }
                var result = _mapper.Map<DetailReviewDto>(value);
                return _responseFactory.Success<DetailReviewDto>(result);
            }
            catch (Exception) { return _responseFactory.Fail<DetailReviewDto>(); }
        }

        public async Task<ResponseDto> UpdateReview(UpdateReviewDto dto)
        {
            try
            {
                var validator = await _updateReviewValidator.ValidateAsync(dto);
                if (!validator.IsValid) { return _responseFactory.FailValidation(validator); }
                var value = await _reviewRepository.GetByIdAsync(dto.Id);
                if (value == null) { return _responseFactory.FailNotFound(); }
                var result = _mapper.Map(dto, value);
                await _reviewRepository.UpdateAsync(result);
                return _responseFactory.Success("Comment uqurla yenilendi");
            }
            catch (Exception) { return _responseFactory.Fail(); }

        }
    }
}
