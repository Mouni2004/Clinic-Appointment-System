using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicAppointmentSystem.Application.DTOs
{
    public class AppointmentWithDoctorDto
    {
        public int AppointmentId { get; set; }
        public DateTime TimeSlot { get; set; }
        public string Status { get; set; }
        public string Notes { get; set; }

        public DoctorDto Doctor { get; set; }
    }
}
