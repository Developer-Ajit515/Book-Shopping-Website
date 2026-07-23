using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ecomm_Project_1.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required]
        public string? Name { get; set; } = string.Empty;

        [Display(Name = "Street Address")]
        public string? StreetAddress { get; set; }

        public string? City { get; set; }

        public string? State { get; set; }

        [Display(Name = "Postal Code")]
        public string? PostalCode { get; set; }

        [Display(Name = "Company")]
        public int? CompanyId { get; set; }

        [ForeignKey("CompanyId")]
        public Company? Company { get; set; }  // ✅ make nullable

        [NotMapped]
        public string? Role { get; set; }

        public string? AuthenticatorKey { get; set; } // For Google Authenticator
        public bool? Is2FAEnabled { get; set; }  // optional custom flag
        public string? TwoFactorSecret { get; set; } // for Authenticator apps
        
        public string OTP { get; set; }
        public DateTime? OTPExpiryTime { get; set; }
        public virtual ICollection<UserAddress> Addresses { get; set; } = new List<UserAddress>(); // ✅ safe initialization
        public DateTime? CreatedAt { get; set; } = DateTime.UtcNow; // ✅ Add this line
    }
}
