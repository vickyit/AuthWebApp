using System.ComponentModel.DataAnnotations;

namespace AuthWebApp.Service.UserLogins.Dto
{
    public class CreateUserLoginDto
    {
        [Required(ErrorMessage = "UserName is required")]
        [StringLength(50, ErrorMessage = "UserName must be less than 50 characters")]
        public string UserName { get; set; } = string.Empty;

        [Required(ErrorMessage = "MobileNumber is required")]
        [Phone(ErrorMessage = "Invalid Mobile Number")]
        [StringLength(10, ErrorMessage = "MobileNumber must be less than 10 digits")]
        public string MobileNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required")]
        [DataType(DataType.Password)]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters long")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Confirm Password is required")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Password and Confirm Password must match")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
