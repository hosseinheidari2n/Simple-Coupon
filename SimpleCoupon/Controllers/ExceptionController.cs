using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SimpleCoupon.Controllers
{
    [ApiExplorerSettings(GroupName = "Exception")]
    [Route("api/[controller]")]
    [ApiController]
    public class ExceptionController : ControllerBase
    {
        [HttpGet("exception")]
        public IActionResult ThrowException()
        {
            throw new Exception("خطای تستی - مدیریت خطای سراسری");
        }

        [HttpGet("notfound")]
        public IActionResult ThrowNotFoundException()
        {
            throw new KeyNotFoundException("منبع مورد نظر یافت نشد");
        }

        [HttpGet("badrequest")]
        public IActionResult ThrowBadRequestException()
        {
            throw new ArgumentException("داده‌های ارسالی نامعتبر هستند");
        }
    }
}
