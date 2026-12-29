using System.ComponentModel.DataAnnotations;

namespace DharmaPatro.ViewModels
{
    public class RegisterViewModel
    {
        public string Role { get; set; } = "User";

        [Required]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [Required]
        [Phone]
        [Display(Name = "Phone")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} characters long.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [DataType(DataType.Password)]
        [Display(Name = "Confirm password")]
        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; } = string.Empty;

        public string? ReturnUrl { get; set; }

        // Pandit-specific fields
        [Display(Name = "Location")]
        public string? Location { get; set; }

        [Display(Name = "District")]
        public string? District { get; set; }

        [Display(Name = "Province")]
        public string? Province { get; set; }

        [Display(Name = "Experience (Years)")]
        public int ExperienceYears { get; set; }

        [Display(Name = "Specializations (comma separated)")]
        public string? Specializations { get; set; }

        [Display(Name = "Languages")]
        public string? Languages { get; set; }

        [Display(Name = "Base Price (NPR)")]
        public decimal BasePrice { get; set; }

        [Display(Name = "Biography")]
        public string? Biography { get; set; }
    }
}
