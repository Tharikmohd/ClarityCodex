namespace Claritycodex.Interfaces.Services
{
    public interface IPasswordOtpService
    {
        Task<bool> SendOtpAsync(int userId,string email,string purpose);

        Task<bool> VerifyOtpAsync(int userId,string otp,string purpose);
    }
}