using ClinicAppointmentSystem.Application.DTOs;
using ClinicAppointmentSystem.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace ClinicAppointmentSystem.API.Controllers
{
    
    [ApiController]
    [Route("")]
    public class AdminDashboardController : ControllerBase
    {
        private readonly IUserService _userService;

        public AdminDashboardController(IUserService userService)
        {
            _userService = userService;
        }

       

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
