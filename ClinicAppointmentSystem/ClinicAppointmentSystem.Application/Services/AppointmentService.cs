using ClinicAppointmentSystem.Application.DTOs;
using ClinicAppointmentSystem.Application.Interfaces;
using ClinicAppointmentSystem.Domain.Entities;
using ClinicAppointmentSystem.Domain.Enums;
using ClinicAppointmentSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ClinicAppointmentSystem.Application.Services
{
    public class AppointmentService : IAppointmentService
    {
        private readonly ClinicDbContext _context;

    public AppointmentService(ClinicDbContext context)
    {
        _context = context;
    }
        public async Task<IEnumerable<DoctorDto>> GetAllDoctorsAsync()
        {
            return await _context.UserRoles
                .Where(u => u.Role.Name == UserRoleType.Doctor)
                .Select(u => new DoctorDto
                {
                    Id = u.UserId,
                    Name = u.User.Username // Fix: Use 'Username' property instead of 'Name' as 'User' does not have a 'Name' property
                })
                .ToListAsync();
        }


        // 1️⃣ Patient books appointment
        public async Task<Appointment> BookAppointmentAsync(int patientId, int doctorId, DateTime timeSlot, string notes)
        {
            // Check if doctor is available at that time
            bool isSlotTaken = await _context.Appointments
                .AnyAsync(a => a.DoctorId == doctorId && a.TimeSlot == timeSlot);

            if (isSlotTaken)
                throw new InvalidOperationException("This time slot is already booked for the doctor.");

            var appointment = new Appointment
            {
                PatientId = patientId,
                DoctorId = doctorId,
                TimeSlot = timeSlot,
                Status = AppointmentStatus.Pending,
                Notes = notes
            };

             _context.Appointments.Add(appointment);
            await _context.SaveChangesAsync();

            return appointment;
        }


        // 2️⃣ Patient views their appointments
        public async Task<IEnumerable<AppointmentWithDoctorDto>> GetAppointmentsForPatientAsync(int patientId)
        {
            return await _context.Appointments
                .Where(a => a.PatientId == patientId)
                .OrderBy(a => a.TimeSlot)
                .Select(a => new AppointmentWithDoctorDto
                {
                    AppointmentId = a.Id,
                    TimeSlot = a.TimeSlot,
                    Status = a.Status.ToString(),
                    Notes = a.Notes,
                    Doctor = a.Doctor == null ? null : new DoctorDto
                    {
                        Id = a.Doctor.UserId,
                        Name = a.Doctor.Username
                    }
                })
                .ToListAsync();
        }

        public async Task<IEnumerable<AppointmentWithDoctorDto>> GetAppointmentsForDoctorAsync(int doctorId)
        {
            return await _context.Appointments
                .Where(a => a.DoctorId == doctorId)
                .OrderBy(a => a.TimeSlot)
                .Select(a => new AppointmentWithDoctorDto
                {
                    AppointmentId = a.Id,
                    TimeSlot = a.TimeSlot,
                    Status = a.Status.ToString(),
                    Notes = a.Notes,
                    Doctor = a.Doctor == null ? null : new DoctorDto
                    {
                        Id = a.Doctor.UserId,
                        Name = a.Doctor.Username
                    }
                })
                .ToListAsync();
        }


        // 4️⃣ Admin views all appointments
        public async Task<IEnumerable<Appointment>> GetAllAppointmentsAsync()
    {
        return await _context.Appointments
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
            .ToListAsync();
    }

    // 5️⃣ Doctor updates appointment status
    public async Task<bool> UpdateAppointmentStatusAsync(int appointmentId, AppointmentStatus status, string notes = null, int doctorId = 0)
    {
        var appointment = await _context.Appointments.FindAsync(appointmentId);

        if (appointment == null)
            throw new KeyNotFoundException("Appointment not found.");

        // Ensure doctor can only manage their own appointments
        if (doctorId != 0 && appointment.DoctorId != doctorId)
            throw new UnauthorizedAccessException("You are not authorized to update this appointment.");

        appointment.Status = status;

        if (!string.IsNullOrWhiteSpace(notes))
            appointment.Notes = notes;

        _context.Appointments.Update(appointment);
        await _context.SaveChangesAsync();
        return true;
    }
}
}
