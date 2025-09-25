using Bookworm.DTO.Users;

namespace Bookworm.Services.Interfaces
{
    public interface IAuthService
    {
        Task<UserResponseDto> SignupAsync(UserSignupDto dto);
        Task<UserResponseDto> LoginAsync(UserLoginDto dto);
        Task LogoutAsync(string token);
    }
}
