using System.ComponentModel.DataAnnotations;

namespace Ecomm_Project_1.Models.ViewModels
{
    public class Verify2FAVM
    {
        [Required(ErrorMessage = "Verification code is required")]
        [Display(Name = "OTP Code")]
        [StringLength(10, ErrorMessage = "Code must be between 4 and 10 characters", MinimumLength = 4)]
        public string Code { get; set; }

        [Display(Name = "Remember this device")]
        public bool RememberMe { get; set; }

        // Add this property
        public string UserId { get; set; }
    }
}
