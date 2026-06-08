using SimpleCoupon.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SimpleCoupon.Repository
{
    public interface ICouponRepo
    {
        Task AddCoupon(Coupon coupon);
        Task Save();
        Task<bool> IsExist(string code);
        Task<bool> IsExist(int id);
        Task Delete(string code);
        Task<Coupon> GetCouponByCode(string code);
    }
}
