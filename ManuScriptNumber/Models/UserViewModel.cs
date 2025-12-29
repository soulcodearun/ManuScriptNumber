using System.ComponentModel.DataAnnotations;

namespace ManuScriptNumber.Models
{
    public class UserViewModel
    {
            [Required]
            [Display(Name = "User ID")]
            public string UserId { get; set; } = null!;

            [Required]
            [EmailAddress]
            [Display(Name = "Email")]
            public string EMail { get; set; } = null!;

            [Required]
            [DataType(DataType.Password)]
            [Display(Name = "Password")]
            public string Password { get; set; } = null!;

            [Required]
            [DataType(DataType.Password)]
            [Display(Name = "Confirm Password")]
            [Compare("Password", ErrorMessage = "Passwords do not match")]
            public string ConfirmPassword { get; set; } = null!;
        
    }
}
