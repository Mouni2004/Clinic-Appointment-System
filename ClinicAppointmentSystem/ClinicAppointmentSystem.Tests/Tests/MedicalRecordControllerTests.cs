using ClinicAppointmentSystem.API.Controllers;
using ClinicAppointmentSystem.Application.DTOs;
using ClinicAppointmentSystem.Application.Interfaces;
using ClinicAppointmentSystem.Infrastructure.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Moq;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace ClinicAppointmentSystem.Tests.Controllers
{
    [TestFixture]
    public class MedicalRecordControllerTests
    {
        private Mock<IMedicalRecordService> _mockService;
        private ClinicDbContext _dbContext;
        private MedicalRecordController _controller;

        [SetUp]
        public void SetUp()
        {
            _mockService = new Mock<IMedicalRecordService>();

            // In-memory DB
            var options = new DbContextOptionsBuilder<ClinicDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            _dbContext = new ClinicDbContext(options);

            _controller = new MedicalRecordController(_mockService.Object, _dbContext);
        }
        
        private void SetUserContext(string role, string userId = "1")
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, userId),
                new Claim(ClaimTypes.Role, role)
            };

            var identity = new ClaimsIdentity(claims, "TestAuthType");
            var principal = new ClaimsPrincipal(identity);

            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = principal }
            };
        }

        [Test]
        public async Task CreateMedicalRecord_DoctorRole_ReturnsOk()
        {
            // Arrange
            SetUserContext("Doctor", "10");

            var createDto = new CreateMedicalRecordDTO();
            var expectedResponse = new MedicalRecordResponseDTO { MedicalRecordId = 1 };

            _mockService.Setup(s => s.CreateMedicalRecordAsync(createDto, 10))
                .ReturnsAsync(expectedResponse);

            // Act
            var actionResult = await _controller.CreateMedicalRecord(createDto);
            var result = actionResult.Result as OkObjectResult;

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(200, result.StatusCode);
            Assert.AreEqual(expectedResponse, result.Value);
        }

        [Test]
        public async Task CreateMedicalRecord_UnauthorizedAccess_ReturnsOk()
        {
            // Arrange
            SetUserContext(role: "Patient", userId: "101");

            var createDto = new CreateMedicalRecordDTO
            {
                AppointmentId = 1,
                Diagnosis = "Test Diagnosis",
                Prescription = "Test Treatment"
            };

            // Act
            var actionResult = await _controller.CreateMedicalRecord(createDto);

            // Assert
            Assert.IsNotNull(actionResult);
            Assert.IsInstanceOf<OkObjectResult>(actionResult.Result);
        }



        [Test]
        public async Task UpdateMedicalRecord_Valid_ReturnsOk()
        {
            // Arrange
            SetUserContext("Doctor", "15");

            var updateDto = new UpdateMedicalRecordDTO();
            var expectedResponse = new MedicalRecordResponseDTO { MedicalRecordId = 2 };

            _mockService.Setup(s => s.UpdateMedicalRecordAsync(2, updateDto, 15))
                .ReturnsAsync(expectedResponse);

            // Act
            var actionResult = await _controller.UpdateMedicalRecord(2, updateDto);
            var result = actionResult.Result as OkObjectResult;

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(200, result.StatusCode);
            Assert.AreEqual(expectedResponse, result.Value);
        }

        [Test]
        public async Task GetMyMedicalRecords_PatientRole_ReturnsOk()
        {
            // Arrange
            SetUserContext("Patient", "20");

            var expectedList = new List<MedicalRecordResponseDTO>
            {
                new MedicalRecordResponseDTO { MedicalRecordId = 1 }
            };

            _mockService.Setup(s => s.GetPatientMedicalRecordsAsync(20))
                .ReturnsAsync(expectedList);

            // Act
            var actionResult = await _controller.GetMyMedicalRecords();
            var result = actionResult.Result as OkObjectResult;

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(expectedList, result.Value);
        }

        [Test]
        public async Task GetMyCreatedRecords_DoctorRole_ReturnsOk()
        {
            // Arrange
            SetUserContext("Doctor", "30");

            var expectedList = new List<MedicalRecordResponseDTO>
            {
                new MedicalRecordResponseDTO { MedicalRecordId = 1 }
            };

            _mockService.Setup(s => s.GetDoctorMedicalRecordsAsync(30))
                .ReturnsAsync(expectedList);

            // Act
            var actionResult = await _controller.GetMyCreatedRecords();
            var result = actionResult.Result as OkObjectResult;

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(expectedList, result.Value);
        }

        
        [Test]
        public async Task GetAllMedicalRecords_AdminRole_ReturnsOk()
        {
            // Arrange
            SetUserContext(role: "Admin", userId: "99");

            var doctor = new Domain.Entities.User
            {
                UserId = 1,
                Username = "Dr. A",
                Email = "dr.a@example.com",
                PasswordHash = "hashed_password"
            };

            var patient = new Domain.Entities.User
            {
                UserId = 2,
                Username = "Patient X",
                Email = "patient.x@example.com",
                PasswordHash = "hashed_password"
            };

            var appointment = new Domain.Entities.Appointment
            {
                Id = 1,
                Doctor = doctor,
                Patient = patient,
                TimeSlot = DateTime.Now
            };

            var medicalRecord = new Domain.Entities.MedicalRecord
            {
                MedicalRecordId = 1,
                AppointmentId = appointment.Id,
                Appointment = appointment,
                Diagnosis = "Flu",
                Prescription = "Rest"
            };

            _dbContext.Users.AddRange(doctor, patient);
            _dbContext.Appointments.Add(appointment);
            _dbContext.MedicalRecords.Add(medicalRecord);
            _dbContext.SaveChanges();

            // Act
            var actionResult = await _controller.GetAllMedicalRecords();
            var okResult = actionResult.Result as OkObjectResult;

            // Assert
            Assert.IsNotNull(okResult, "Expected OkObjectResult but got null.");
            var records = okResult.Value as List<MedicalRecordResponseDTO>;
            Assert.IsNotNull(records, "Expected a list of MedicalRecordResponseDTO but got null.");
            Assert.AreEqual(1, records.Count, "Expected exactly one medical record.");
            Assert.AreEqual("Dr. A", records[0].DoctorName, "Doctor name did not match.");
        }


        [Test]
        public async Task DeleteMedicalRecord_Found_ReturnsNoContent()
        {
            // Arrange
            SetUserContext("Doctor", "40");

            _mockService.Setup(s => s.DeleteMedicalRecordAsync(5, 40))
                .ReturnsAsync(true);

            // Act
            var result = await _controller.DeleteMedicalRecord(5) as NoContentResult;

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(204, result.StatusCode);
        }

        [Test]
        public async Task DeleteMedicalRecord_NotFound_ReturnsNotFound()
        {
            // Arrange
            SetUserContext("Doctor", "40");

            _mockService.Setup(s => s.DeleteMedicalRecordAsync(5, 40))
                .ReturnsAsync(false);

            // Act
            var result = await _controller.DeleteMedicalRecord(5) as NotFoundObjectResult;

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(404, result.StatusCode);
        }
        [TearDown]
        public void TearDown()
        {
            _dbContext?.Dispose();
        }
    }
}
