using ClinicAppointmentSystem.Application.DTOs;


namespace ClinicAppointmentSystem.Application.Interfaces
{
    public interface IUserService
    {


        Task EnsureAdminCreatedAsync();
    //Task RegisterPatientAsync(UserRegistrationDTO dto);
       // Task RegisterDoctorAsync(UserRegistrationDTO dto);
        Task RegisterUserAsync(UserRegistrationDto dto);
        Task<string> LoginAsync(LoginDto dto); // return JWT token 
        Task AssignRoleAsync(AssignRoleDto dto);

        Task DeleteUserAsync(int userId);

        Task<bool> IsEmailUniqueAsync(string email);



        Task<UserProfileDto> GetUserProfileAsync(string username);
        Task<List<UserProfileDto>> GetAllUsersAsync();
    }
}
