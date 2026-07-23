// RefundOtp.cs
using System;
using System.ComponentModel.DataAnnotations;

namespace Ecomm_Project_DataAccess_1.Models
{
    public class RefundOtp
    {
        [Key]
        public int Id { get; set; }

        // phone in E.164 format
        public string PhoneNumber { get; set; } = string.Empty;

        // store OTP hashed in production (demo uses plain for simplicity)
        public string OtpCode { get; set; } = string.Empty;

        public int OrderId { get; set; }

        public DateTime Expiry { get; set; }

        public int Attempts { get; set; } = 0;

        public bool Used { get; set; } = false;
    }
}
