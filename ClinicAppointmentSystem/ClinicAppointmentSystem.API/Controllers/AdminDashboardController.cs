using ClinicAppointmentSystem.Application.DTOs;
using ClinicAppointmentSystem.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace ClinicAppointmentSystem.API.Controllers
{
    //[Authorize(Policy = "AdminOnly")]
    [ApiController]
    
    public class AdminDashboardController : ControllerBase
    {
        private readonly IUserService _userService;

        public AdminDashboardController(IUserService userService)
        {
            _userService = userService;
        }

       /* [HttpPost("register/admin")]
        //[Authorize(Roles = "Admin")]
        public async Task<IActionResult> RegisterAdmin([FromBody] UserRegistrationDTO dto)
        {
            await _userService.RegisterAdminAsync(dto);
            return Ok(new
            {
                success = true,
                message = "Admin registered successfully",
                //data = dto
            });
        }*/

     /*   [HttpPost("register/doctor")]
       // [Authorize(Roles = "Admin")]
        public async Task<IActionResult> RegisterDoctor([FromBody] UserRegistrationDTO dto)
        {
            await _userService.RegisterDoctorAsync(dto);
            return Ok(new
            {
                success = true,
                message = "Doctor registered successfully",
                //data = dto
            });
        }*/

        [Authorize(Roles = "Admin")]
        [HttpPost("assign-role")]
        public async Task<IActionResult> AssignRole([FromBody] AssignRoleDto dto)
        {
            await _userService.AssignRoleAsync(dto);
            return Ok(new
            {
                success = true,
                message = $"Role '{dto.Role}' assigned to user {dto.UserId}",
                //data = dto
            });
        }

       [Authorize(Roles = "Admin")]
        [HttpGet("GetAllUsers")]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _userService.GetAllUsersAsync();
            return Ok(new
            {
                success = true,
                message = "Users retrieved successfully",
                data = users
            });
        }

      /*  [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginDTO dto)
        {
            var token = await _userService.LoginAsync(dto);
            if (token == null)
            {
                return Unauthorized(new
                {
                    success = false,
                    message = "Invalid credentials"
                });
            }

            return Ok(new
            {
                success = true,
                message = "Login successful",
                token = token,
                expiresIn = 7200
            });
        }*/

       // [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            try
            {
                await _userService.DeleteUserAsync(id);
                return Ok(new
                {
                    success = true,
                    message = $"User with ID {id} deleted successfully"
                });
            }
            catch (Exception ex)
            {
                return NotFound(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }
    }
}
