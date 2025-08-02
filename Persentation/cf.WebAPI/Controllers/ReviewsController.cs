using cf.Application.DTOs.ReviewDtos;
using cf.Application.Services.Abstract;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace cf.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReviewsController : BaseController
    {
        private readonly IReviewServices _reviewServices;
        public ReviewsController(IReviewServices reviewServices)
        {
            _reviewServices = reviewServices;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllReviews()
        {
            var respons = await _reviewServices.GetAllReviews();
            return CreateResponse(respons);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetReviewsById(int id)
        {
            var respons = await _reviewServices.GetReviewById(id);
            return CreateResponse(respons);
        }
        [HttpPost]
        public async Task<IActionResult> AddReview(CreateReviewDto dto)
        {
            var respons = await _reviewServices.AddReview(dto); 
            return CreateResponse(respons);
        }
        [HttpPut]
        public async Task<IActionResult> UpdateReview(UpdateReviewDto dto)
        {
            var respons = await _reviewServices.UpdateReview(dto);
            return CreateResponse(respons);
        }
        [Authorize(Roles ="admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteReview(int id)
        {
            var respons = await _reviewServices.DeleteReview(id);
            return CreateResponse(respons);
        }
    }
}
