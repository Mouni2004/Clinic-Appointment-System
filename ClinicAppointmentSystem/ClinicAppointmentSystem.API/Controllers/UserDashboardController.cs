using ClinicAppointmentSystem.Application.DTOs;
using ClinicAppointmentSystem.Application.Interfaces;
using ClinicAppointmentSystem.Infrastructure.Data;
using ClinicAppointmentSystem.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace ClinicAppointmentSystem.API.Controllers
{
    [ApiController]
   
    public class UserDashboardController : ControllerBase
    {
        private readonly IUserService _userService;
       

        public UserDashboardController(IUserService userService)
        {
            _userService = userService;
            
        }

        [HttpPost("register")]
        public async Task<IActionResult> RegisterUser([FromBody] UserRegistrationDto dto)
        {
            if (await _userService.IsEmailTakenAsync(dto.Email))
            {
                return Conflict(new
                {
                    success = false,
                    message = "Email is already registered."
                });
             }


           
    

                // Check if role is Doctor or Admin
            if (dto.Role == UserRoleType.Doctor || dto.Role == UserRoleType.Admin)
            {
                // Only allow if current user is admin
                if (!User.Identity.IsAuthenticated || !User.IsInRole("Admin"))
                {
                    return Forbid("Only Admin can register Doctor or Admin users.");
                }
            }
            else
            {
                // If no role provided or role is something else (like Patient), set default role
                if (dto.Role == 0) // assuming 0 is default / None
                    dto.Role = UserRoleType.Patient;
            }
            

            await _userService.RegisterUserAsync(dto);
            return Ok(new
            {
                success = true,
                message = $"{dto.Role} registered successfully"
            });
        }


        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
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
                
            });
        }

        [Authorize]
        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            var username = User.Identity?.Name;
            if (string.IsNullOrEmpty(username))
            {
                return Unauthorized(new
                {
                    success = false,
                    message = "User identity not found."
                });
            }

            var profile = await _userService.GetUserProfileAsync(username);
            return Ok(new
            {
                success = true,
                message = "Profile retrieved successfully",
                data = profile
            });
        }
    }
}
