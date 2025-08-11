using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using ClinicAppointmentSystem.Domain.Enums;

namespace ClinicAppointmentSystem.Application.DTOs
{
    public class UserProfileDto
    {
        [Required]
        public int UserId { get; set; }

        [Required, StringLength(50)]
        public string Username { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        public List<UserRoleType> Roles { get; set; }
    }
}
