using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SimpleCoupon.Models
{
    public class Coupon
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public float Value { get; set; }
        public float MinPurchaseAmount { get; set; }
        public DiscountType DiscountType { get; set; }
        public DateTime ExpirationDate { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreationDate { get; set; }
    }
    public enum DiscountType
    {
        Percentage,
        FixedAmount
    }
}
