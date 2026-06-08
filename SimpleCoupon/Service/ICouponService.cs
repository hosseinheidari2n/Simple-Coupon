using SimpleCoupon.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SimpleCoupon.Service
{
    public interface ICouponService
    {
        Task<ServiceResult<string>> AddCoupon(CouponDto coupon);
        Task<ServiceResult<string>> DeleteCoupon(string code);
        Task<ServiceResult<CouponResultDto>> ValidationCoupon(string code , float purchaseAmount);
    }
}
