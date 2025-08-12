using ClinicAppointmentSystem.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicAppointmentSystem.Application.Interfaces
{
    public interface IMedicalRecordService
    {
        Task<MedicalRecordResponseDTO> CreateMedicalRecordAsync(CreateMedicalRecordDTO createDto, int doctorId);
        Task<MedicalRecordResponseDTO> UpdateMedicalRecordAsync(int medicalRecordId, UpdateMedicalRecordDTO updateDto, int doctorId);
        Task<List<MedicalRecordResponseDTO>> GetPatientMedicalRecordsAsync(int patientId);
        Task<MedicalRecordResponseDTO> GetMedicalRecordByIdAsync(int medicalRecordId, int userId, string userRole);
        Task<List<MedicalRecordResponseDTO>> GetDoctorMedicalRecordsAsync(int doctorId);
        Task<bool> DeleteMedicalRecordAsync(int medicalRecordId, int doctorId);
    }
}
