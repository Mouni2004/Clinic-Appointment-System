using ClinicAppointmentSystem.Domain.Enums;
using System.ComponentModel.DataAnnotations;



namespace ClinicAppointmentSystem.Application.DTOs
{
    public class UserRegistrationDto
    {
        [Required(ErrorMessage = "Username is required.")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Username must be between 3 and 50 characters.")]
        public string Username { get; set; }

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email address format.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password is required.")]
        [RegularExpression(
            @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$",
            ErrorMessage = "Password must be at least 8 characters long, include uppercase, lowercase, digit, and special character."
        )]
        
        public string Password { get; set; } = "Default@123";

        [Required(ErrorMessage = "Role is required.")]
        
        public UserRoleType Role { get; set; } = UserRoleType.Patient;
    }
}
