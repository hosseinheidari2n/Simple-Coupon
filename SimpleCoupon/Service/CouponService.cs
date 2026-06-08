using SimpleCoupon.Dtos;
using SimpleCoupon.Models;
using SimpleCoupon.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SimpleCoupon.Service
{
    public class CouponService : ICouponService
    {
        private readonly ICouponRepo couponRepo;

        public CouponService(ICouponRepo couponRepo)
        {
            this.couponRepo = couponRepo;
        }

        public async Task<ServiceResult<string>> AddCoupon(CouponDto coupon)
        {
            if (coupon.DiscountType == DiscountType.Percentage)
            {
                if (!(coupon.Value >= 1 && coupon.Value <= 100))
                {
                    return ServiceResult<string>.Forbidden("درصد تخفیف باید بین 1 و 100 باشد");
                }
            }
            else if(coupon.DiscountType == DiscountType.FixedAmount)
            {
                if (coupon.Value <= 0)
                {
                    return ServiceResult<string>.Forbidden("مقدار تخفیف باید بزرگتر از 0 باشد");
                }
            }
            var isExist = await couponRepo.IsExist(coupon.Code);
            if (isExist)
            {
                return ServiceResult<string>.Conflict("این کد تخفیف از قبل موجود است");
            }
            var c = new Coupon
            {
                Code = coupon.Code,
                CreationDate = DateTime.Now,
                DiscountType = coupon.DiscountType,
                ExpirationDate = coupon.ExpirationDate,
                IsActive = coupon.IsActive,
                MinPurchaseAmount = coupon.MinPurchaseAmount,
                Value = coupon.Value
            };
            await couponRepo.AddCoupon(c);
            await couponRepo.Save();
            return ServiceResult<string>.Success(null, "کد تخفیف اضافه شد");
        }

        public async Task<ServiceResult<string>> DeleteCoupon(string code)
        {
            var isExit = await couponRepo.IsExist(code);
            if (!isExit)
            {
                return ServiceResult<string>.NotFound("کد تخفیف با این کد وجود ندارد");
            }
            await couponRepo.Delete(code);
            await couponRepo.Save();
            return ServiceResult<string>.Success(null, "کد تخفیف حذف شد");
        }

        public async Task<ServiceResult<CouponResultDto>> ValidationCoupon(string code, float purchaseAmount)
        {
            var coupon = await couponRepo.GetCouponByCode(code);
            if (coupon == null)
            {
                return ServiceResult<CouponResultDto>.NotFound("همچین کد تخفیفی وجود ندارد");
            }
            if (!coupon.IsActive)
            {
                return ServiceResult<CouponResultDto>.BadRequest("کد تخفیف فعال نیست");
            }
            if (coupon.ExpirationDate < DateTime.Now)
            {
                return ServiceResult<CouponResultDto>.BadRequest("کد تخفیف تاریخ گذشته است");
            }
            if (coupon.MinPurchaseAmount > purchaseAmount)
            {
                return ServiceResult<CouponResultDto>.BadRequest("مقدار خرید از مینیمم خرید این کد کمتر است");
            }

            float discountAmount = coupon.DiscountType == DiscountType.Percentage
                    ? purchaseAmount * (coupon.Value / 100)
                    : coupon.Value;

            float newProductPrice = purchaseAmount - discountAmount;

            if (newProductPrice < 0)
                newProductPrice = 0;

            return ServiceResult<CouponResultDto>.Success(new CouponResultDto
            {
                DiscountAmount = discountAmount,
                NewProductPrice = newProductPrice
            }, null);
        }
    }
}
