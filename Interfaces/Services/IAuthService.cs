using Claritycodex.DTOs.Auth;

namespace Claritycodex.Interfaces.Services
{
    public interface IAuthService
    {
        Task<AuthResponseDto> RegistrationAsync(RegisterDto dto);
        Task<AuthResponseDto> LoginAsync(LoginDto dto);
        Task<AuthResponseDto> ForgotPasswordAsync(ForgotPasswordDto dto);
        Task<AuthResponseDto> ResetPasswordAsync(ResetPasswordDto dto);
        Task<AuthResponseDto> RequestChangePasswordOtpAsync(int userId, ChangePasswordRequestDto dto);

        Task<AuthResponseDto> ConfirmChangePasswordAsync(int userId, ChangePasswordDto dto);

    }
}
