using NUnit.Framework;
using Moq;
using ClinicAppointmentSystem.Application.Interfaces;
using ClinicAppointmentSystem.Application.DTOs;
using ClinicAppointmentSystem.Domain.Entities;
using ClinicAppointmentSystem.Domain.Enums;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using ClinicAppointmentSystem.Controllers;


namespace ClinicAppointmentSystem.Tests
{
    [TestFixture]
    public class AppointmentControllerTests
    {
        private Mock<IAppointmentService> _appointmentServiceMock;
        private AppointmentController _controller;

        [SetUp]
        public void Setup()
        {
            _appointmentServiceMock = new Mock<IAppointmentService>();
            _controller = new AppointmentController(_appointmentServiceMock.Object);

            // Setup mock user identity with Patient role and ID claim (ID = 1)
            var user = new ClaimsPrincipal(new ClaimsIdentity(new Claim[]
            {
                new Claim(ClaimTypes.NameIdentifier, "1"),
                new Claim(ClaimTypes.Role, "Patient")
            }, "mockAuth"));

            _controller.ControllerContext = new ControllerContext()
            {
                HttpContext = new DefaultHttpContext() { User = user }
            };
        }

        [Test]
        public async Task BookAppointment_ValidRequest_ReturnsOkWithAppointment()
        {
            // Arrange
            var appointmentDto = new AppointmentDto
            {
                DoctorId = "2",
                AppointmentDate = DateTime.Now.AddDays(1),
                Notes = "Test booking"
            };

            var fakeAppointment = new Appointment
            {
                Id = 10,
                PatientId = 1,
                DoctorId = 2,
                TimeSlot = appointmentDto.AppointmentDate,
                Notes = appointmentDto.Notes,
                Status = AppointmentStatus.Accepted
            };

            _appointmentServiceMock
                .Setup(s => s.BookAppointmentAsync(1, 2, appointmentDto.AppointmentDate, appointmentDto.Notes))
                .ReturnsAsync(fakeAppointment);

            // Act
            var result = await _controller.BookAppointment(appointmentDto);

            // Assert
            Assert.IsInstanceOf<OkObjectResult>(result);
            var okResult = (OkObjectResult)result;
            Assert.IsNotNull(okResult.Value);
            Assert.AreEqual(fakeAppointment, okResult.Value);

            _appointmentServiceMock.Verify(s => s.BookAppointmentAsync(1, 2, appointmentDto.AppointmentDate, appointmentDto.Notes), Times.Once);
        }

        [Test]
        public async Task BookAppointment_InvalidUserId_ReturnsBadRequest()
        {
            // Arrange
            var userWithoutId = new ClaimsPrincipal(new ClaimsIdentity(new Claim[]
            {
                // No NameIdentifier claim
                new Claim(ClaimTypes.Role, "Patient")
            }));

            _controller.ControllerContext.HttpContext.User = userWithoutId;

            var appointmentDto = new AppointmentDto
            {
                DoctorId = "2",
                AppointmentDate = DateTime.Now.AddDays(1),
                Notes = "Test"
            };

            // Act
            var result = await _controller.BookAppointment(appointmentDto);

            // Assert
            Assert.IsInstanceOf<BadRequestObjectResult>(result);
        }

        [Test]
        public async Task BookAppointment_InvalidDoctorId_ReturnsBadRequest()
        {
            // Arrange
            var appointmentDto = new AppointmentDto
            {
                DoctorId = "invalid", // not a number
                AppointmentDate = DateTime.Now.AddDays(1),
                Notes = "Test"
            };

            // Act
            var result = await _controller.BookAppointment(appointmentDto);

            // Assert
            Assert.IsInstanceOf<BadRequestObjectResult>(result);
        }

        [Test]
        public async Task GetMyAppointments_ValidUser_ReturnsOkWithAppointments()
        {
            // Arrange
            var fakeAppointments = new List<AppointmentWithDoctorDto>
            {
                new AppointmentWithDoctorDto
                {
                    AppointmentId = 1,
                    TimeSlot = DateTime.Now.AddDays(1),
                    Status = AppointmentStatus.Accepted.ToString(),
                    Notes = "Follow-up",
                    Doctor = new DoctorDto { Name = "Dr. Smith" }
                },
                new AppointmentWithDoctorDto
                {
                    AppointmentId = 2,
                    TimeSlot = DateTime.Now.AddDays(2),
                    Status = AppointmentStatus.Completed.ToString(),
                    Notes = "Routine check-up",
                    Doctor = new DoctorDto { Name = "Dr. Jones" }
                }
            };

            _appointmentServiceMock
                .Setup(s => s.GetAppointmentsForPatientAsync(1))
                .ReturnsAsync(fakeAppointments);

            // Act
            var result = await _controller.GetMyAppointments();

            // Assert
            Assert.IsInstanceOf<OkObjectResult>(result);
            var okResult = (OkObjectResult)result;
            Assert.AreEqual(fakeAppointments, okResult.Value);
        }
        
        

    }
}
