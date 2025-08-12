using ClinicAppointmentSystem.Application.DTOs;
using ClinicAppointmentSystem.Domain.Entities;
using ClinicAppointmentSystem.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicAppointmentSystem.Application.Interfaces
{
    public interface IAppointmentService
    {
        Task<IEnumerable<DoctorDto>> GetAllDoctorsAsync();

        Task<Appointment> BookAppointmentAsync(int patientId, int doctorId, DateTime timeSlot,string notes);
        Task<IEnumerable<AppointmentWithDoctorDto>> GetAppointmentsForPatientAsync(int patientId);
        Task<IEnumerable<AppointmentWithDoctorDto>> GetAppointmentsForDoctorAsync(int doctorId);
        Task<IEnumerable<Appointment>> GetAllAppointmentsAsync(); // Admin
        Task<bool> UpdateAppointmentStatusAsync(int appointmentId, AppointmentStatus status, string notes = null, int doctorId = 0);
    }
}
