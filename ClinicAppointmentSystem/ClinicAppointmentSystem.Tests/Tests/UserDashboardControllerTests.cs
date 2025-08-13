using ClinicAppointmentSystem.API.Controllers;
using ClinicAppointmentSystem.Application.DTOs;
using ClinicAppointmentSystem.Application.Interfaces;
using ClinicAppointmentSystem.Domain.Enums;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using NUnit.Framework;
using System.Security.Claims;
using System.Threading.Tasks;

namespace ClinicAppointmentSystem.Tests.Controllers
{
    [TestFixture]
    public class UserDashboardControllerTests
    {
        private Mock<IUserService> _userServiceMock;
        private UserDashboardController _controller;

        [SetUp]
        public void Setup()
        {
            _userServiceMock = new Mock<IUserService>();
            _controller = new UserDashboardController(_userServiceMock.Object);
        }

        // Helper method to read properties from anonymous objects
        private static object GetProp(object obj, string propName)
        {
            return obj.GetType().GetProperty(propName).GetValue(obj, null);
        }

        // ---------- REGISTER USER TESTS ----------

        [Test]
        public async Task RegisterUser_EmailExists_ReturnsBadRequest()
        {
            var dto = new UserRegistrationDto { Email = "test@example.com", Role = UserRoleType.Patient };
            _userServiceMock.Setup(s => s.IsEmailUniqueAsync(dto.Email)).ReturnsAsync(true);

            var result = await _controller.RegisterUser(dto) as BadRequestObjectResult;

            Assert.IsNotNull(result);
            var response = result.Value;
            Assert.IsFalse((bool)GetProp(response, "success"));
            Assert.AreEqual("Email already exists.", GetProp(response, "message"));
        }

        [Test]
        public async Task RegisterUser_DoctorRoleWithoutAdmin_ReturnsForbid()
        {
            var dto = new UserRegistrationDto { Email = "doc@example.com", Role = UserRoleType.Doctor };
            _userServiceMock.Setup(s => s.IsEmailUniqueAsync(dto.Email)).ReturnsAsync(false);

            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            };

            var result = await _controller.RegisterUser(dto);
            Assert.IsInstanceOf<ForbidResult>(result);
        }

        [Test]
        public async Task RegisterUser_ValidPatient_ReturnsOk()
        {
            var dto = new UserRegistrationDto { Email = "pat@example.com", Role = UserRoleType.Patient };
            _userServiceMock.Setup(s => s.IsEmailUniqueAsync(dto.Email)).ReturnsAsync(false);

            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            };

            var result = await _controller.RegisterUser(dto) as OkObjectResult;

            Assert.IsNotNull(result);
            var response = result.Value;
            Assert.IsTrue((bool)GetProp(response, "success"));
            Assert.AreEqual($"{dto.Role} registered successfully", GetProp(response, "message"));
        }

        // ---------- LOGIN TESTS ----------

        [Test]
        public async Task Login_InvalidCredentials_ReturnsUnauthorized()
        {
            var dto = new LoginDto { Email = "test@example.com", Password = "wrong" };
            _userServiceMock.Setup(s => s.LoginAsync(dto)).ReturnsAsync((string)null);

            var result = await _controller.Login(dto) as UnauthorizedObjectResult;

            Assert.IsNotNull(result);
            var response = result.Value;
            Assert.IsFalse((bool)GetProp(response, "success"));
            Assert.AreEqual("Invalid credentials", GetProp(response, "message"));
        }

        [Test]
        public async Task Login_ValidCredentials_ReturnsOkWithToken()
        {
            var dto = new LoginDto { Email = "test@example.com", Password = "pass" };
            _userServiceMock.Setup(s => s.LoginAsync(dto)).ReturnsAsync("sampleToken");

            var result = await _controller.Login(dto) as OkObjectResult;

            Assert.IsNotNull(result);
            var response = result.Value;
            Assert.IsTrue((bool)GetProp(response, "success"));
            Assert.AreEqual("Login successful", GetProp(response, "message"));
            Assert.AreEqual("sampleToken", GetProp(response, "token"));
        }

        // ---------- GET PROFILE TESTS ----------

        [Test]
        public async Task GetProfile_UserNotAuthenticated_ReturnsUnauthorized()
        {
            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            };

            var result = await _controller.GetProfile() as UnauthorizedObjectResult;

            Assert.IsNotNull(result);
            var response = result.Value;
            Assert.IsFalse((bool)GetProp(response, "success"));
            Assert.AreEqual("User identity not found.", GetProp(response, "message"));
        }

        [Test]
        public async Task GetProfile_ValidUser_ReturnsProfile()
        {
            var username = "testuser";
            var profile = new UserProfileDto { Username = "Test User" }; // Use the correct type for the profile

            _userServiceMock.Setup(s => s.GetUserProfileAsync(username)).ReturnsAsync(profile); // Ensure the type matches the method signature

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, username)
            };

            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(new ClaimsIdentity(claims, "mock"))
                }
            };

            var result = await _controller.GetProfile() as OkObjectResult;

            Assert.IsNotNull(result);
            var response = result.Value;
            Assert.IsTrue((bool)GetProp(response, "success"));
            Assert.AreEqual("Profile retrieved successfully", GetProp(response, "message"));
            Assert.AreEqual(profile, GetProp(response, "data"));
        }
    }
}
