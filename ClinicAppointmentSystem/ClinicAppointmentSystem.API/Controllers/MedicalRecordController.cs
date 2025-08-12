using ClinicAppointmentSystem.Application.DTOs;
using ClinicAppointmentSystem.Application.Interfaces;
using ClinicAppointmentSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ClinicAppointmentSystem.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    [Authorize]
    public class MedicalRecordController : ControllerBase
    {
        private readonly IMedicalRecordService _medicalRecordService;
        private readonly ClinicDbContext _context;

        public MedicalRecordController(IMedicalRecordService medicalRecordService, ClinicDbContext context)
        {
            _medicalRecordService = medicalRecordService;
            _context = context;
        }

        /// <summary>
        /// Create a new medical record for a completed appointment (Doctor only)
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Doctor")]
        public async Task<ActionResult<MedicalRecordResponseDTO>> CreateMedicalRecord([FromBody] CreateMedicalRecordDTO createDto)
        {
            try
            {
                var doctorId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var result = await _medicalRecordService.CreateMedicalRecordAsync(createDto, doctorId);
                return Ok(result);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        /// <summary>
        /// Update an existing medical record (Doctor only - own records)
        /// </summary>
        [HttpPut("/UpdateMedicalRecord/{id}")]
        [Authorize(Roles = "Doctor")]
        public async Task<ActionResult<MedicalRecordResponseDTO>> UpdateMedicalRecord(int id, [FromBody] UpdateMedicalRecordDTO updateDto)
        {
            try
            {
                var doctorId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var result = await _medicalRecordService.UpdateMedicalRecordAsync(id, updateDto, doctorId);
                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        /// <summary>
        /// Get all medical records for the current patient
        /// </summary>
        [HttpGet("/PatientMedicalRecords")]
        [Authorize(Roles = "Patient")]
        public async Task<ActionResult<List<MedicalRecordResponseDTO>>> GetMyMedicalRecords()
        {
            try
            {
                var patientId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var result = await _medicalRecordService.GetPatientMedicalRecordsAsync(patientId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        /// <summary>
        /// Get all medical records created by the current doctor
        /// </summary>
        [HttpGet("/DoctorMedicalRecords")]
        [Authorize(Roles = "Doctor")]
        public async Task<ActionResult<List<MedicalRecordResponseDTO>>> GetMyCreatedRecords()
        {
            try
            {
                var doctorId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var result = await _medicalRecordService.GetDoctorMedicalRecordsAsync(doctorId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        /// <summary>
        /// Get all medical records in the system (Admin only)
        /// </summary>
        [HttpGet("/AllMedicalRecord")]
        public async Task<ActionResult<List<MedicalRecordResponseDTO>>> GetAllMedicalRecords()
        {
            try
            {
                // Check if user is admin
                var userRole = User.FindFirst(ClaimTypes.Role)?.Value ?? "";
                if (userRole != "Admin")
                {
                    return Forbid("Can only be accessed by Admin");
                }

                var allRecords = await _context.MedicalRecords
                    .Include(mr => mr.Appointment)
                    .ThenInclude(a => a.Doctor)
                    .Include(mr => mr.Appointment)
                    .ThenInclude(a => a.Patient)
                    .OrderByDescending(mr => mr.Appointment.TimeSlot)
                    .ToListAsync();

                var result = allRecords.Select(mr => new MedicalRecordResponseDTO
                {
                    MedicalRecordId = mr.MedicalRecordId,
                    AppointmentId = mr.AppointmentId,
                    Diagnosis = mr.Diagnosis,
                    Prescription = mr.Prescription,
                    AppointmentDate = mr.Appointment.TimeSlot,
                    DoctorName = mr.Appointment.Doctor.Username,
                    PatientName = mr.Appointment.Patient.Username
                }).ToList();

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        /// <summary>
        /// Delete a medical record (Doctor only - own records)
        /// </summary>
        [HttpDelete("/DeleteMedicalRecords/{id}")]
        //[HttpGet("/DoctorMedicalRecords")]
        [Authorize(Roles = "Doctor")]
        public async Task<ActionResult> DeleteMedicalRecord(int id)
        {
            try
            {
                var doctorId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var result = await _medicalRecordService.DeleteMedicalRecordAsync(id, doctorId);

                if (!result)
                {
                    return NotFound("Medical record not found.");
                }

                return NoContent();
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}
