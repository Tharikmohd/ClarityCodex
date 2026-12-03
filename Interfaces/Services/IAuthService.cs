using Claritycodex.DTOs.Auth;

namespace Claritycodex.Interfaces.Services
{
    public interface IAuthService
    {
        Task<AuthResponseDto> RegistrationAsync(RegisterDto dto);
        Task<AuthResponseDto> LoginAsync(LoginDto dto);

    }
}
