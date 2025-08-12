
    using ClinicAppointmentSystem.Application.DTOs;
    using ClinicAppointmentSystem.Application.Interfaces;
    using ClinicAppointmentSystem.Domain.Enums;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using System;
    using System.Threading.Tasks;
    using System.Security.Claims;


namespace ClinicAppointmentSystem.Controllers
    {
        [ApiController]

        public class AppointmentController : ControllerBase
        {
            private readonly IAppointmentService _appointmentService;

            public AppointmentController(IAppointmentService appointmentService)
            {
                _appointmentService = appointmentService;
            }
        [Authorize(Roles = "Patient,Admin")]
        [HttpGet("doctors")]
        public async Task<IActionResult> GetDoctorIds()
        {
            var doctors = await _appointmentService.GetAllDoctorsAsync();
            return Ok(doctors);
        }


        // Book a new appointment
        [Authorize(Roles = "Patient")]
        [HttpPost("BookAppointment")]
        public async Task<IActionResult> BookAppointment([FromBody] AppointmentDto appointmentDto)
        {
            var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value; // Extract from JWT
            if (!int.TryParse(userIdString, out var userId))
            {
                return BadRequest("Invalid user ID.");
            }

            if (!int.TryParse(appointmentDto.DoctorId, out var doctorId))
            {
                return BadRequest("Invalid doctor ID.");
            }

            var appointment = await _appointmentService.BookAppointmentAsync(
                userId,
                doctorId,
                appointmentDto.AppointmentDate,
                appointmentDto.Notes
            );

            return Ok(appointment);
        }

        // Fix for CS1503: Convert 'userId' from string to int before passing it to the service method
        [Authorize(Roles = "Patient")]
        [HttpGet("PatientAppointments")]
        public async Task<IActionResult> GetMyAppointments()
        {
            var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdString, out var userId))
            {
                return BadRequest("Invalid user ID.");
            }
          var appointments= await _appointmentService.GetAppointmentsForPatientAsync(userId);
            return Ok(appointments);
        }

            


        [Authorize(Roles = "Doctor")]
        [HttpGet("DoctorAppointments")]
        public async Task<IActionResult> GetMySchedule()
        {
            var doctorIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(doctorIdString, out var doctorId))
            {
                return BadRequest("Invalid doctor ID.");
            }
            return Ok(await _appointmentService.GetAppointmentsForDoctorAsync(doctorId));
        }

            // Update appointment status (Accept/Reject)
            [Authorize(Roles = "Doctor")]
            [HttpPut("UpdateAppointment")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateAppointmentStatusDto statusDto)
        {
            var doctorIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(doctorIdString, out var doctorId))
            {
                return BadRequest("Invalid doctor ID.");
            }

            // Fix for CS1503: Convert 'statusDto.Status' to 'AppointmentStatus' and pass it as the second argument
            // Fix for CS1503: Pass 'null' for the optional 'notes' parameter
            await _appointmentService.UpdateAppointmentStatusAsync(id, statusDto.Status, null, doctorId);
            return NoContent();
        }

            // Add notes to appointment
            //[Authorize(Roles = "Doctor")]
            //[HttpPut("add-notes/{id}")]
            //public async Task<IActionResult> AddNotes(int id, [FromBody] AppointmentNotesDto notesDto)
            //{
            //    var doctorId = User.FindFirst("id")?.Value;
            //    await _appointmentService.AddAppointmentNotesAsync(id, doctorId, notesDto);
            //    return NoContent();
            //}

            // ---------------------------
            // ADMIN ACTIONS
            // ---------------------------

            // View all appointments (Admin dashboard)
            [Authorize(Roles = "Admin")]
            [HttpGet("AllAppointment")]
            public async Task<IActionResult> GetAllAppointments()
            {
                return Ok(await _appointmentService.GetAllAppointmentsAsync());
            }
        }
    }
