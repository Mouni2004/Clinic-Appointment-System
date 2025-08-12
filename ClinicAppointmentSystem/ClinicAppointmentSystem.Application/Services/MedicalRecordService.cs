using ClinicAppointmentSystem.Application.DTOs;
using ClinicAppointmentSystem.Application.Interfaces;
using ClinicAppointmentSystem.Domain.Entities;
using ClinicAppointmentSystem.Domain.Enums;
using ClinicAppointmentSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicAppointmentSystem.Application.Services
{
    public class MedicalRecordService : IMedicalRecordService
    {
        private readonly ClinicDbContext _context;

        public MedicalRecordService(ClinicDbContext context)
        {
            _context = context;
        }

        public async Task<MedicalRecordResponseDTO> CreateMedicalRecordAsync(CreateMedicalRecordDTO createDto, int doctorId)
        {
            // Verify appointment exists and belongs to the doctor
            var appointment = await _context.Appointments
                .Include(a => a.Doctor)
                .Include(a => a.Patient)
                .FirstOrDefaultAsync(a => a.Id == createDto.AppointmentId && a.DoctorId == doctorId);

            if (appointment == null)
            {
                throw new UnauthorizedAccessException("Appointment not found or you don't have permission to add medical records for this appointment.");
            }

            // Check if appointment is completed
            if (appointment.Status != AppointmentStatus.Completed)
            {
                throw new InvalidOperationException("Medical records can only be added to completed appointments.");
            }

            // Check if medical record already exists for this appointment
            var existingRecord = await _context.MedicalRecords
                .FirstOrDefaultAsync(mr => mr.AppointmentId == createDto.AppointmentId);

            if (existingRecord != null)
            {
                throw new InvalidOperationException("Medical record already exists for this appointment.");
            }

            var medicalRecord = new MedicalRecord
            {
                AppointmentId = createDto.AppointmentId,
                Diagnosis = createDto.Diagnosis,
                Prescription = createDto.Prescription
            };

            _context.MedicalRecords.Add(medicalRecord);
            await _context.SaveChangesAsync();

            return new MedicalRecordResponseDTO
            {
                MedicalRecordId = medicalRecord.MedicalRecordId,
                AppointmentId = medicalRecord.AppointmentId,
                Diagnosis = medicalRecord.Diagnosis,
                Prescription = medicalRecord.Prescription,
                AppointmentDate = appointment.TimeSlot,
                DoctorName = appointment.Doctor.Username,
                PatientName = appointment.Patient.Username
            };
        }

        public async Task<MedicalRecordResponseDTO> UpdateMedicalRecordAsync(int medicalRecordId, UpdateMedicalRecordDTO updateDto, int doctorId)
        {
            var medicalRecord = await _context.MedicalRecords
                .Include(mr => mr.Appointment)
                .ThenInclude(a => a.Doctor)
                .Include(mr => mr.Appointment)
                .ThenInclude(a => a.Patient)
                .FirstOrDefaultAsync(mr => mr.MedicalRecordId == medicalRecordId);

            if (medicalRecord == null)
            {
                throw new KeyNotFoundException("Medical record not found.");
            }

            if (medicalRecord.Appointment.DoctorId != doctorId)
            {
                throw new UnauthorizedAccessException("You don't have permission to update this medical record.");
            }

            medicalRecord.Diagnosis = updateDto.Diagnosis;
            medicalRecord.Prescription = updateDto.Prescription;

            await _context.SaveChangesAsync();

            return new MedicalRecordResponseDTO
            {
                MedicalRecordId = medicalRecord.MedicalRecordId,
                AppointmentId = medicalRecord.AppointmentId,
                Diagnosis = medicalRecord.Diagnosis,
                Prescription = medicalRecord.Prescription,
                AppointmentDate = medicalRecord.Appointment.TimeSlot,
                DoctorName = medicalRecord.Appointment.Doctor.Username,
                PatientName = medicalRecord.Appointment.Patient.Username
            };
        }

        public async Task<List<MedicalRecordResponseDTO>> GetPatientMedicalRecordsAsync(int patientId)
        {
            var medicalRecords = await _context.MedicalRecords
                .Include(mr => mr.Appointment)
                .ThenInclude(a => a.Doctor)
                .Include(mr => mr.Appointment)
                .ThenInclude(a => a.Patient)
                .Where(mr => mr.Appointment.PatientId == patientId)
                .OrderByDescending(mr => mr.Appointment.TimeSlot)
                .ToListAsync();

            return medicalRecords.Select(mr => new MedicalRecordResponseDTO
            {
                MedicalRecordId = mr.MedicalRecordId,
                AppointmentId = mr.AppointmentId,
                Diagnosis = mr.Diagnosis,
                Prescription = mr.Prescription,
                AppointmentDate = mr.Appointment.TimeSlot,
                DoctorName = mr.Appointment.Doctor.Username,
                PatientName = mr.Appointment.Patient.Username
            }).ToList();
        }

        public async Task<MedicalRecordResponseDTO> GetMedicalRecordByIdAsync(int medicalRecordId, int userId, string userRole)
        {
            var medicalRecord = await _context.MedicalRecords
                .Include(mr => mr.Appointment)
                .ThenInclude(a => a.Doctor)
                .Include(mr => mr.Appointment)
                .ThenInclude(a => a.Patient)
                .FirstOrDefaultAsync(mr => mr.MedicalRecordId == medicalRecordId);

            if (medicalRecord == null)
            {
                throw new KeyNotFoundException("Medical record not found.");
            }

            // Check permissions
            if (userRole == "Patient" && medicalRecord.Appointment.PatientId != userId)
            {
                throw new UnauthorizedAccessException("You don't have permission to view this medical record.");
            }
            else if (userRole == "Doctor" && medicalRecord.Appointment.DoctorId != userId)
            {
                throw new UnauthorizedAccessException("You don't have permission to view this medical record.");
            }

            return new MedicalRecordResponseDTO
            {
                MedicalRecordId = medicalRecord.MedicalRecordId,
                AppointmentId = medicalRecord.AppointmentId,
                Diagnosis = medicalRecord.Diagnosis,
                Prescription = medicalRecord.Prescription,
                AppointmentDate = medicalRecord.Appointment.TimeSlot,
                DoctorName = medicalRecord.Appointment.Doctor.Username,
                PatientName = medicalRecord.Appointment.Patient.Username
            };
        }

        public async Task<List<MedicalRecordResponseDTO>> GetDoctorMedicalRecordsAsync(int doctorId)
        {
            var medicalRecords = await _context.MedicalRecords
                .Include(mr => mr.Appointment)
                .ThenInclude(a => a.Doctor)
                .Include(mr => mr.Appointment)
                .ThenInclude(a => a.Patient)
                .Where(mr => mr.Appointment.DoctorId == doctorId)
                .OrderByDescending(mr => mr.Appointment.TimeSlot)
                .ToListAsync();

            return medicalRecords.Select(mr => new MedicalRecordResponseDTO
            {
                MedicalRecordId = mr.MedicalRecordId,
                AppointmentId = mr.AppointmentId,
                Diagnosis = mr.Diagnosis,
                Prescription = mr.Prescription,
                AppointmentDate = mr.Appointment.TimeSlot,
                DoctorName = mr.Appointment.Doctor.Username,
                PatientName = mr.Appointment.Patient.Username
            }).ToList();
        }

        public async Task<bool> DeleteMedicalRecordAsync(int medicalRecordId, int doctorId)
        {
            var medicalRecord = await _context.MedicalRecords
                .Include(mr => mr.Appointment)
                .FirstOrDefaultAsync(mr => mr.MedicalRecordId == medicalRecordId);

            if (medicalRecord == null)
            {
                return false;
            }

            if (medicalRecord.Appointment.DoctorId != doctorId)
            {
                throw new UnauthorizedAccessException("You don't have permission to delete this medical record.");
            }

            _context.MedicalRecords.Remove(medicalRecord);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
