using Claritycodex.Models;

namespace Claritycodex.Interfaces.Repositories
{
    public interface IPasswordOtpRepository
    {
        Task AddAsync(PasswordOtp otp);
        Task<PasswordOtp?> GetLatestOtpAsync(int userId,string purpose);
        Task UpdateAsync(PasswordOtp otp);
        Task InvalidatePreviousOtpsAsync(int userId, string purpose);
    }
}