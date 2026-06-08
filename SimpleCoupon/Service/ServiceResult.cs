using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SimpleCoupon.Service
{
    public class ServiceResult<T>
    {
        public bool IsSuccess { get; set; }
        public string? Message { get; set; }
        public T? Data { get; set; }
        public ServiceErrorType ErrorType { get; set; } = ServiceErrorType.None;

        public static ServiceResult<T> Success(T data, string? message = null)
        {
            return new ServiceResult<T>
            {
                IsSuccess = true,
                Data = data,
                Message = message,
                ErrorType = ServiceErrorType.Ok
            };
        }

        public static ServiceResult<T> Failure(ServiceErrorType errorType, string message)
        {
            return new ServiceResult<T>
            {
                IsSuccess = false,
                Message = message,
                ErrorType = errorType
            };
        }

        public static ServiceResult<T> NotFound(string message)
            => Failure(ServiceErrorType.NotFound, message);

        public static ServiceResult<T> BadRequest(string message)
            => Failure(ServiceErrorType.BadRequest, message);

        public static ServiceResult<T> Unauthorized(string message)
            => Failure(ServiceErrorType.Unauthorized, message);

        public static ServiceResult<T> Forbidden(string message)
            => Failure(ServiceErrorType.Forbidden, message);

        public static ServiceResult<T> Conflict(string message)
            => Failure(ServiceErrorType.Conflict, message);

        public static ServiceResult<T> InternalError(string message = "خطای داخلی سرور")
            => Failure(ServiceErrorType.InternalError, message);
    }
    public enum ServiceErrorType
    {
        None = 0,
        NotFound = 1,     
        BadRequest = 2,   
        Unauthorized = 3, 
        Forbidden = 4,    
        Conflict = 5,     
        InternalError = 6, 
        Ok = 7
    }
}
