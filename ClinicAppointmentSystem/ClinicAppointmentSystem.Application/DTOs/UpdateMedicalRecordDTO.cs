using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicAppointmentSystem.Application.DTOs
{
    public class UpdateMedicalRecordDTO
    {
        [Required]
        [StringLength(500, MinimumLength = 10)]
        public string Diagnosis { get; set; }

        [Required]
        [StringLength(1000, MinimumLength = 10)]
        public string Prescription { get; set; }
    }
}
