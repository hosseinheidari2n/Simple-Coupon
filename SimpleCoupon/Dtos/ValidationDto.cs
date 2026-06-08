using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SimpleCoupon.Dtos
{
    public class ValidationDto
    {
        public string Code { get; set; }
        public float PurchaseAmount { get; set; }
    }
}
