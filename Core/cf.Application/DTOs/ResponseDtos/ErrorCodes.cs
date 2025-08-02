using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cf.Application.DTOs.ResponseDtos
{
    public static class ErrorCodes
    {
        public const string NotFound = "NotFound";
        public const string BadRequest = "BadRequest";//
        public const string Unauthorized = "Unauthorized";
        public const string Forbidden = "Forbidden"; //icazen var lakin girisin mehdudlasdirilib
        public const string Exception = "Exception";
        public const string Conflict = "Conflict";
        public const string InternalServerError = "InternalServerError";
        public const string ValidationError = "ValidationError";
        public const string ServiceUnavailable = "ServiceUnavailable";
        public const string Timeout = "Timeout";
        public const  string DoplicateError= "DoplicateError";

        public const string UserNotFound = "UserNotFound";
        public const string UserAlreadyExists = "UserAlreadyExists";
        public const string InvalidCredentials = "InvalidCredentials";
        public const string PasswordTooWeak = "PasswordTooWeak";
        public const string EmailNotConfirmed = "EmailNotConfirmed";
        public const string AccountLocked = "AccountLocked";
        
        public const string ResourceNotFound = "ResourceNotFound";
        public const string ResourceAlreadyExists = "ResourceAlreadyExists";
        public const string ResourceConflict = "ResourceConflict";
       
        public const string PaymentFailed = "PaymentFailed";
        public const string InsufficientFunds = "InsufficientFunds";
        public const string InvalidPaymentMethod = "InvalidPaymentMethod";
    
        public const string ApiRateLimitExceeded = "ApiRateLimitExceeded";
        public const string ExternalServiceUnavailable = "ExternalServiceUnavailable";
        public const string NetworkError = "NetworkError";
  
        public const string TokenExpired = "TokenExpired";
        public const string TokenInvalid = "TokenInvalid";
        public const string AccessDenied = "AccessDenied";
      
        public const string FileNotFound = "FileNotFound";
        public const string FileUploadFailed = "FileUploadFailed";
        public const string InvalidFileFormat = "InvalidFileFormat";
        
    }
}
