using System.ComponentModel.DataAnnotations;

namespace Ecomm_Project_1.Models.ViewModels
{
    public class ForgotPasswordVM
    {
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress]
        [Display(Name = "Registered Email Address")]
        public string Email { get; set; }
    }
}
