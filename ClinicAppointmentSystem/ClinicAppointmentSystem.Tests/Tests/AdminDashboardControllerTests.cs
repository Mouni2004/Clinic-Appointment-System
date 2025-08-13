using ClinicAppointmentSystem.API.Controllers;
using ClinicAppointmentSystem.Application.DTOs;
using ClinicAppointmentSystem.Application.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using ClinicAppointmentSystem.Domain.Enums;

namespace ClinicAppointmentSystem.Tests.Controllers
{
    [TestFixture]
    public class AdminDashboardControllerTests
    {
        private Mock<IUserService> _userServiceMock;
        private AdminDashboardController _controller;

        [SetUp]
        public void Setup()
        {
            _userServiceMock = new Mock<IUserService>();
            _controller = new AdminDashboardController(_userServiceMock.Object);
        }

        // Helper to read props from anonymous objects
        private static object GetProp(object obj, string propName)
        {
            return obj.GetType().GetProperty(propName).GetValue(obj, null);
        }

        // ---------- AssignRole TEST ----------

        [Test]
        public async Task AssignRole_AdminUser_ReturnsOk()
        {
            // Arrange
            var dto = new AssignRoleDto { UserId = 5, Role = UserRoleType.Doctor }; 

            // Mock authentication as Admin
            var claims = new[]
            {
                new Claim(ClaimTypes.Role, "Admin")
            };
            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(new ClaimsIdentity(claims, "mock"))
                }
            };

            _userServiceMock.Setup(s => s.AssignRoleAsync(dto)).Returns(Task.CompletedTask);

            // Act
            var result = await _controller.AssignRole(dto) as OkObjectResult;

            // Assert
            Assert.IsNotNull(result);
            var response = result.Value;
            Assert.IsTrue((bool)GetProp(response, "success"));
            Assert.AreEqual($"Role '{dto.Role}' assigned to user {dto.UserId}", GetProp(response, "message"));
        }

        // ---------- GetAllUsers TEST ----------

        [Test]
        public async Task GetAllUsers_AdminUser_ReturnsUsers()
        {
            // Arrange
            var fakeUsers = new List<UserProfileDto> { new UserProfileDto { UserId = 1, Username = "User1" } };

            var claims = new[]
            {
                new Claim(ClaimTypes.Role, "Admin")
            };
            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(new ClaimsIdentity(claims, "mock"))
                }
            };

            _userServiceMock.Setup(s => s.GetAllUsersAsync()).ReturnsAsync(fakeUsers);

            // Act
            var result = await _controller.GetAllUsers() as OkObjectResult;

            // Assert
            Assert.IsNotNull(result);
            var response = result.Value;
            Assert.IsTrue((bool)GetProp(response, "success"));
            Assert.AreEqual("Users retrieved successfully", GetProp(response, "message"));
            Assert.AreEqual(fakeUsers, GetProp(response, "data"));
        }

        // ---------- DeleteUser TESTS ----------

        [Test]
        public async Task DeleteUser_ValidId_ReturnsOk()
        {
            // Arrange
            var userId = 10;
            _userServiceMock.Setup(s => s.DeleteUserAsync(userId)).Returns(Task.CompletedTask);

            // Act
            var result = await _controller.DeleteUser(userId) as OkObjectResult;

            // Assert
            Assert.IsNotNull(result);
            var response = result.Value;
            Assert.IsTrue((bool)GetProp(response, "success"));
            Assert.AreEqual($"User with ID {userId} deleted successfully", GetProp(response, "message"));
        }

        [Test]
        public async Task DeleteUser_UserNotFound_ReturnsNotFound()
        {
            // Arrange
            var userId = 99;
            _userServiceMock.Setup(s => s.DeleteUserAsync(userId))
                .ThrowsAsync(new Exception("User not found"));

            // Act
            var result = await _controller.DeleteUser(userId) as NotFoundObjectResult;

            // Assert
            Assert.IsNotNull(result);
            var response = result.Value;
            Assert.IsFalse((bool)GetProp(response, "success"));
            Assert.AreEqual("User not found", GetProp(response, "message"));
        }
    }
}
