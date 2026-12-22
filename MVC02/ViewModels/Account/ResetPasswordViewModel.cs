using System.ComponentModel.DataAnnotations;

namespace MVC02.ViewModels.Account
{
    public class ResetPasswordViewModel
    {
        public string Email { get; set; } = default!;
        public string Token { get; set; } = default!;

        [Required(ErrorMessage ="New Password Field is required")]
        [DataType(DataType.Password)]
        [Display(Name ="New Password")]
        public string NewPassword { get; set; } = default!;

        [Required(ErrorMessage = "Confirm Password Field is required")]
        [DataType(DataType.Password)]
        [Display(Name = "Confirm Password")]
        [Compare(nameof(NewPassword),ErrorMessage ="Passwords don't Match each other")]
        public string ConfirmPassword { get; set; } = default!;
    }
}
