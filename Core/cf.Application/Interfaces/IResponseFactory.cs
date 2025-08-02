using cf.Application.DTOs.ResponseDtos;
using cf.Application.DTOs.ResponseDtos.DeleteResponseDto;
using FluentValidation.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cf.Application.Interfaces
{
    public interface IResponseFactory
    {
        ResponseDto Fail(string? message = null);
        ResponseDto BadRequest(string? message = null);
        ResponseDto<T> Fail<T>(string? message = null) where T : class;
        ResponseDto<List<T>> FailList<T>(string? message = null) where T : class;
        ResponseDto Success(string? message = null);
        ResponseDto<T> Success<T>(T data, string? message = null) where T : class;
        ResponseDto<List<T>> SuccessList<T>(List<T> data, string? message = null) where T : class;

        ResponseDto FailNotFound(string? message = null);
        ResponseDto<T> FailNotFound<T>(string? message = null) where T : class;
        ResponseDto<List<T>> FailListNotFound<T>(string? message = null) where T : class;
        ResponseDto FailValidation(ValidationResult validationResult);
        ResponseDto<T> FailValidation<T>(ValidationResult validation) where T : class;

        ResponseDto DuplicateFail(string? message = null);
        ResponseDto FailUnauthorized(string? message = null);

    }
}
