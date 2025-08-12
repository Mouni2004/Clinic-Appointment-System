using ClinicAppointmentSystem.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicAppointmentSystem.Application.DTOs
{
    public class UpdateAppointmentStatusDto
    {
        public AppointmentStatus Status { get; set; }
    }

}
