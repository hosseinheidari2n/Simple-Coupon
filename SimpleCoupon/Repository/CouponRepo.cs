using Microsoft.EntityFrameworkCore;
using SimpleCoupon.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SimpleCoupon.Repository
{
    public class CouponRepo : ICouponRepo
    {
        private readonly ApplicationDbContext context;

        public CouponRepo(ApplicationDbContext context)
        {
            this.context = context;
        }

        public async Task AddCoupon(Coupon coupon)
        {
            await context.Coupons.AddAsync(coupon);
        }

        public async Task Delete(string code)
        {
            var coupon = await context.Coupons.Where(c => c.Code == code).FirstOrDefaultAsync();
            context.Coupons.Remove(coupon);
        }

        public async Task<Coupon> GetCouponByCode(string code)
        {
            var coupon = await context.Coupons
                .Where(c => c.Code == code)
                .AsNoTracking()
                .FirstOrDefaultAsync();
            return coupon;
        }

        public async Task<bool> IsExist(string code)
        {
            return await context.Coupons.AnyAsync(c => c.Code == code);
        }

        public async Task<bool> IsExist(int id)
        {
            return await context.Coupons.AnyAsync(c => c.Id == id);
        }

        public async Task Save()
        {
            await context.SaveChangesAsync();
        }
    }
}
