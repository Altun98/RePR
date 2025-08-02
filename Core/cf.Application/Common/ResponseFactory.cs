using cf.Application.DTOs.ResponseDtos;
using cf.Application.DTOs.ResponseDtos.DeleteResponseDto;
using cf.Application.Interfaces;
using FluentValidation.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cf.Application.Common
{
    public class ResponseFactory : IResponseFactory
    {
        public ResponseDto Fail(string? message = null)
        {
            return new ResponseDto
            {
                Success = false,
                ErrorCode = ErrorCodes.Exception,
                Message = message ?? "Xeta bas verdi"
            };
        }

        public ResponseDto<T> Fail<T>(string? message = null) where T : class
        {
            return new ResponseDto<T>
            {
                Success = false,
                Data = null,
                ErrorCode = ErrorCodes.Exception,
                Message = message ?? "Xeta bas verdi"
            };
        }

        public ResponseDto<List<T>> FailListNotFound<T>(string? message = null) where T : class
        {
            return new ResponseDto<List<T>>
            {
                Data = null,
                Success = false,
                ErrorCode = ErrorCodes.NotFound,
                Message = message ?? "Melumat tapilmir "
            };
        }

        public ResponseDto<List<T>> FailList<T>(string? message = null) where T : class
        {
            return new ResponseDto<List<T>>
            {
                Success = false,
                Data = null,
                ErrorCode = ErrorCodes.Exception,
                Message = message ?? "Xeta bas verdi"
            };
        }

        public ResponseDto FailNotFound(string? message = null)
        {
            return new ResponseDto
            {
                Success = false,
                Message = message ?? "Melumat tapilmadi",
                ErrorCode = ErrorCodes.NotFound
            };
        }

        public ResponseDto<T> FailNotFound<T>(string? message = null) where T : class
        {
            return new ResponseDto<T>
            {
                Data = null,
                Success = false,
                ErrorCode = ErrorCodes.NotFound,
                Message = message ?? "Melumat tapilmadi"
            };
        }

        public ResponseDto FailValidation(ValidationResult validationResult)
        {
            return new ResponseDto
            {
                Success = false,
                ErrorCode = ErrorCodes.ValidationError,
                Message = string.Join(" | ", validationResult.Errors.Select(x => x.ErrorMessage))
            };
        }

        public ResponseDto Success(string? message = null)
        {
            return new ResponseDto
            {
                Success = true,
                Message = message ?? " Uqurlu emeliyyat"
            };
        }

        public ResponseDto<T> Success<T>(T data, string? message = null) where T : class
        {
            return new ResponseDto<T>
            {
                Success = true,
                Data = data,
                Message = message ?? "Uğurlu əməliyyat"
            };
        }

        public ResponseDto<List<T>> SuccessList<T>(List<T> data, string? message = null) where T : class
        {
            return new ResponseDto<List<T>>
            {
                Success = true,
                Data = data,
                Message = message ?? "Uğurlu əməliyyat"
            };
        }

        public ResponseDto DuplicateFail(string? message = null)
        {
            return new ResponseDto
            {
                Success = false,
                Message = message ?? "Eyni melumat sistemde movcuddur",
                ErrorCode = ErrorCodes.DoplicateError
            };
        }

        public ResponseDto FailUnauthorized(string? message = null)
        {
            return new ResponseDto
            {
                Success = false,
                Message = message ?? "Icazesiz giris",
                ErrorCode = ErrorCodes.Unauthorized
            };
        }

        public ResponseDto<T> FailValidation<T>(ValidationResult validation) where T : class
        {
            return new ResponseDto<T>
            {
                Success = false,
                Data = null,
                ErrorCode = ErrorCodes.ValidationError,
                Message = string.Join(" | ", validation.Errors.Select(x => x.ErrorMessage))
            };
        }

        public ResponseDto BadRequest(string? message = null)
        {
            return new ResponseDto
            {
                Success = false,
                ErrorCode = ErrorCodes.BadRequest,
                Message = message ?? "Xeta bas verdi"
            };
        }
    }
}
