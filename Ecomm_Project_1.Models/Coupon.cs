using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecomm_Project_1.Models
{
    public class Coupon
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string DiscountType { get; set; } = "Percent"; // or "Amount"
        public decimal Discount { get; set; }
        public bool IsActive { get; set; } = true;
    }
}