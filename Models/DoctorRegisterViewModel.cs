using System.ComponentModel.DataAnnotations;

namespace ClinicSystem.Models
{
    // Doctor self-registration: creates a doctor record and a Doctor login together
    public class DoctorRegisterViewModel
    {
        [Required(ErrorMessage = "Full name is required.")]
        [StringLength(100)]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = "";

        [Required(ErrorMessage = "Specialty is required.")]
        [StringLength(80)]
        public string Specialty { get; set; } = "";

        [Required(ErrorMessage = "Phone number is required.")]
        [RegularExpression(@"^[0-9+\-\s]{7,15}$", ErrorMessage = "Enter a valid phone number.")]
        public string Phone { get; set; } = "";

        [EmailAddress(ErrorMessage = "Enter a valid email address.")]
        [StringLength(100)]
        public string? Email { get; set; }

        [Required(ErrorMessage = "Choose a username.")]
        [StringLength(30, MinimumLength = 3, ErrorMessage = "Username must be 3 to 30 characters.")]
        [RegularExpression(@"^[A-Za-z0-9_.]+$", ErrorMessage = "Use letters, numbers, dots or underscores only.")]
        public string Username { get; set; } = "";

        [Required(ErrorMessage = "Choose a password.")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = "";

        [Required(ErrorMessage = "Please confirm your password.")]
        [Compare(nameof(Password), ErrorMessage = "Passwords do not match.")]
        [DataType(DataType.Password)]
        [Display(Name = "Confirm Password")]
        public string ConfirmPassword { get; set; } = "";

        // Given by the clinic so that only real doctors can create a Doctor login
        [Required(ErrorMessage = "Enter the clinic access code.")]
        [DataType(DataType.Password)]
        [Display(Name = "Clinic Access Code")]
        public string AccessCode { get; set; } = "";
    }
}
