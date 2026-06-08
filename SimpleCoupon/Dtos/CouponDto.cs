using SimpleCoupon.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SimpleCoupon.Dtos
{
    public class CouponDto
    {
        public string Code { get; set; }
        public float Value { get; set; }
        public float MinPurchaseAmount { get; set; }
        public DiscountType DiscountType { get; set; }
        public DateTime ExpirationDate { get; set; }
        public bool IsActive { get; set; }
    }
}
