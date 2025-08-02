using Azure;
using cf.Application.DTOs.ResponseDtos;
using cf.Application.DTOs.ResponseDtos.DeleteResponseDto;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace cf.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BaseController : ControllerBase
    {
        protected IActionResult CreateResponse<T>(ResponseDto<T> response) where T : class
        {
            if (response == null)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Response is null");
            }
            if (response.Success)
            {
                return Ok(response);
            }
            return HandlerError(response);
        }
        protected IActionResult CreateResponse(ResponseDto response)
        {
            if (response == null)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Response is null");
            }
            if (response.Success)
            {
                return Ok(response);
            }
            return HandlerError(response);
        }
        private IActionResult HandlerError(ResponseDto response)
        {
            return response.ErrorCode switch
            {
                ErrorCodes.NotFound => NotFound(response),
                ErrorCodes.Unauthorized => Unauthorized(response),
                ErrorCodes.BadRequest => BadRequest(response),
                ErrorCodes.DoplicateError => Conflict(response),
                ErrorCodes.ValidationError => UnprocessableEntity(response),
                ErrorCodes.NetworkError => StatusCode(StatusCodes.Status503ServiceUnavailable, response),
                ErrorCodes.InternalServerError => StatusCode(StatusCodes.Status500InternalServerError, response),
                ErrorCodes.Exception => StatusCode(StatusCodes.Status500InternalServerError, response),
                ErrorCodes.Forbidden => StatusCode(StatusCodes.Status403Forbidden, response),
                _ => BadRequest(response)
            };
        }
        private IActionResult HandlerError<T>(ResponseDto<T> response) where T : class
        {
            return response.ErrorCode switch
            {
                ErrorCodes.NotFound => NotFound(response),
                ErrorCodes.Unauthorized => Unauthorized(response),
                ErrorCodes.BadRequest => BadRequest(response),
                ErrorCodes.DoplicateError => Conflict(response),
                ErrorCodes.ValidationError => UnprocessableEntity(response),
                ErrorCodes.NetworkError => UnprocessableEntity(response),
                ErrorCodes.InternalServerError => StatusCode(StatusCodes.Status500InternalServerError, response),
                ErrorCodes.Exception => StatusCode(StatusCodes.Status500InternalServerError, response),
                ErrorCodes.Forbidden => StatusCode(StatusCodes.Status403Forbidden, response),
                _ => BadRequest(response)
            };
        }
    }
}
