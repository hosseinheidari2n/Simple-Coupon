using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SimpleCoupon.Dtos;
using SimpleCoupon.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SimpleCoupon.Controllers
{
    [ApiExplorerSettings(GroupName = "Coupon")]
    [Route("api/[controller]")]
    [ApiController]
    public class CouponController : BaseApiController
    {
        private ICouponService couponService;

        public CouponController(ICouponService couponService)
        {
            this.couponService = couponService;
        }
        [HttpPost]
        public async Task<IActionResult> AddCoupon([FromBody] CouponDto couponDto)
        {
            var result = await couponService.AddCoupon(couponDto);
            if (result.IsSuccess)
            {
                return StatusCode(201 , result.Message);
            }
            else
            {
                return ToActionResult(result);
            }
        }

        [HttpDelete("remove")]
        public async Task<IActionResult> DeleteCoupon([FromQuery] string code)
        {
            var result = await couponService.DeleteCoupon(code);
            return ToActionResult(result);
        }

        [HttpPost("validation")]
        public async Task<IActionResult> Validation([FromBody] ValidationDto dto)
        {
            var result = await couponService.ValidationCoupon(dto.Code , dto.PurchaseAmount);
            return ToActionResult(result);
        }
    }
}
