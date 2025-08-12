using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicAppointmentSystem.Application.DTOs
{
    public class AppointmentDto
    {
        public string DoctorId { get; set; }
        public DateTime AppointmentDate { get; set; }
        public string? Notes { get; set; }

        public DoctorDto Doctor { get; set; }
    }
}
