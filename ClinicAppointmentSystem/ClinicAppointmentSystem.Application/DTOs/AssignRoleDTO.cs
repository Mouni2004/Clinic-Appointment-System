using System.ComponentModel.DataAnnotations;
using ClinicAppointmentSystem.Domain.Enums;

namespace ClinicAppointmentSystem.Application.DTOs
{
    public class AssignRoleDto
    {
        [Required(ErrorMessage = "UserId is required.")]
        public int UserId { get; set; }

        [Required(ErrorMessage = "Role is required.")]
        public UserRoleType Role { get; set; }
    }
}
