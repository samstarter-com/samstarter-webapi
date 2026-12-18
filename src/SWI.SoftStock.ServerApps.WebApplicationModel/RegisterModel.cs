namespace SWI.SoftStock.ServerApps.WebApplicationModel
{
    using System.ComponentModel.DataAnnotations;

    public class RegisterModel
    {
        [Required]
        [RegularExpression(@"^[A-Za-z0-9._@+-]+$", ErrorMessage = "User name may contain letters, numbers, and . _ @ + - only; spaces are not allowed.")]
        [Display(Name = "User name")]
        public string UserName { get; set; }

        [Required]
        [DataType(DataType.EmailAddress)]
        [Display(Name = "Email address")]
        public string Email { get; set; }

        [Required]
        [DataType(DataType.Text)]
        [Display(Name = "Company name")]
        public string CompanyName { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} characters long.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Confirm password")]
        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; }

        public string BaseAddress { get; set; }
    }
}