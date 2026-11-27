using System;
using System.ComponentModel.DataAnnotations;

namespace StudentPredictionSystem.Models
{
    public class User
    {
        public string Id { get; set; } = Guid.NewGuid().ToString("N");

        [Required]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        public string PasswordHash { get; set; } = string.Empty;

        [Required]
        public string Role { get; set; } = "Faculty / Professor"; // "Faculty / Professor", "Academic Advisor", "Student", "Administrator"

        public string Department { get; set; } = "Computer Science & Engineering";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public string Initials
        {
            get
            {
                if (string.IsNullOrWhiteSpace(FullName)) return "U";
                var parts = FullName.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length == 1) return parts[0].Substring(0, Math.Min(2, parts[0].Length)).ToUpper();
                return $"{parts[0][0]}{parts[^1][0]}".ToUpper();
            }
        }
    }

    public class LoginViewModel
    {
        [Required(ErrorMessage = "Email address is required.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        [Display(Name = "Institutional Email")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required.")]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "Keep me signed in")]
        public bool RememberMe { get; set; } = true;

        public string? ReturnUrl { get; set; }
    }

    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Full Name is required.")]
        [StringLength(80, MinimumLength = 2, ErrorMessage = "Full name must be between 2 and 80 characters.")]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Institutional email is required.")]
        [EmailAddress(ErrorMessage = "Please provide a valid institutional email.")]
        [Display(Name = "Institutional Email")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select your academic role.")]
        [Display(Name = "Academic Role")]
        public string Role { get; set; } = "Faculty / Professor";

        [Required(ErrorMessage = "Department is required.")]
        [Display(Name = "Academic Department")]
        public string Department { get; set; } = "Computer Science & Engineering";

        [Required(ErrorMessage = "Password is required.")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters long.")]
        [DataType(DataType.Password)]
        [Display(Name = "Create Password")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please confirm your password.")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Passwords do not match.")]
        [Display(Name = "Confirm Password")]
        public string ConfirmPassword { get; set; } = string.Empty;

        [Range(typeof(bool), "true", "true", ErrorMessage = "You must accept the terms of service and academic privacy policy.")]
        [Display(Name = "I agree to the Terms of Service & FERPA Academic Privacy Policy")]
        public bool AgreeTerms { get; set; }

        public string? ReturnUrl { get; set; }
    }
}
