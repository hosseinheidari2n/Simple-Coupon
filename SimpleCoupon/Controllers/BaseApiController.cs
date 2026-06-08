using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SimpleCoupon.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SimpleCoupon.Controllers
{
    [ApiController]
    public abstract class BaseApiController : ControllerBase
    {
        protected IActionResult ToActionResult<T>(ServiceResult<T> result)
        {
            if (result.IsSuccess)
            {
                if (result.Data?.Equals(default) == true && result.Message?.Contains("حذف") == true)
                    return NoContent();

                return Ok(result.Data);
            }

            return result.ErrorType switch
            {
                ServiceErrorType.NotFound => NotFound(CreateErrorResponse(result.Message)),
                ServiceErrorType.BadRequest => BadRequest(CreateErrorResponse(result.Message)),
                ServiceErrorType.Unauthorized => Unauthorized(CreateErrorResponse(result.Message)),
                ServiceErrorType.Forbidden => StatusCode(403, CreateErrorResponse(result.Message)),
                ServiceErrorType.Conflict => Conflict(CreateErrorResponse(result.Message)),
                _ => StatusCode(500, CreateErrorResponse(result.Message ?? "خطای داخلی سرور"))
            };
        }

        private object CreateErrorResponse(string? message)
            => new { error = message, timestamp = DateTime.Now };
    }
}
