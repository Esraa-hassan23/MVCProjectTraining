using System.ComponentModel.DataAnnotations;

namespace MVC02.ViewModels.Account
{
    public class LoginViewModel
    {
        [Required(ErrorMessage ="Email Field is Required")]
        [EmailAddress(ErrorMessage ="Invalid Email Format!")]
        public string Email { get; set; } = default!;

        [Required(ErrorMessage ="Password Field is Required")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = default!;

        [Display(Name = "Remember me")]
        public bool RememberMe { get; set; }
    }
}
