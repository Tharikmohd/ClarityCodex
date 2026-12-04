
using Claritycodex.Interfaces.Repositories;
using Claritycodex.Interfaces.Services;
using Claritycodex.Models;
using Microsoft.AspNetCore.Identity;
using System.Security.Cryptography;

namespace Claritycodex.Services
{
    public class PasswordOtpService : IPasswordOtpService
    {
        private readonly IPasswordOtpRepository otpRepo;
        private readonly IEmailService emailService;
        private readonly IPasswordHasher<PasswordOtp> hasher;

        public PasswordOtpService(IPasswordOtpRepository repository,IEmailService email,
                                            IPasswordHasher<PasswordOtp> passwordHasher)
        {
            otpRepo = repository;
            emailService = email;
            hasher = passwordHasher;
        }

        public async Task<bool> SendOtpAsync(int userId,string email,string purpose)
        {
            if (purpose != "ForgotPassword" &&
                purpose != "ChangePassword")
            {
                throw new ArgumentException("Invalid OTP purpose");
            }            

            // Check resend cooldown
            var latestOtp = await otpRepo.GetLatestOtpAsync(userId, purpose);

            if (latestOtp != null &&
                DateTime.UtcNow < latestOtp.CreatedAt.AddSeconds(60))
            {
                throw new InvalidOperationException(
                    "Please wait 60 seconds before requesting another OTP.");
            }

            // Generate a secure 6-digit OTP
            var otp = RandomNumberGenerator.GetInt32(100000, 1000000)
                .ToString();

            // Invalidate previously generated OTPs
            await otpRepo.InvalidatePreviousOtpsAsync(userId, purpose);

            var otpRecord = new PasswordOtp
            {
                UserId = userId,
                Purpose = purpose,
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddMinutes(5),
                IsUsed = false,
                FailedAttempts = 0
            };

            // Store only the hashed OTP
            otpRecord.OtpHash = hasher.HashPassword(otpRecord, otp);

            await otpRepo.AddAsync(otpRecord);

            try
            {
                var subject = "Claritycodex - Password Verification OTP";

                var body = $@"
                    <h2>Claritycodex</h2>
                    <p>Your password verification OTP is:</p>
                    <h1>{otp}</h1>
                    <p>This OTP expires in 5 minutes.</p>
                    <p>Do not share this OTP with anyone.</p>";

                await emailService.SendEmailAsync(email, subject, body);
            }
            catch
            {
                otpRecord.IsUsed = true;
                await otpRepo.UpdateAsync(otpRecord);
                throw;
            }

            return true;
        }

        public async Task<bool> VerifyOtpAsync(int userId,string otp,string purpose)
        {
            var otpRecord = await otpRepo.GetLatestOtpAsync(
                userId, purpose);

            if (otpRecord == null || otpRecord.IsUsed ||otpRecord.ExpiresAt <= DateTime.UtcNow ||
                                                                otpRecord.FailedAttempts >= 5)
            {
                return false;
            }

            var result = hasher.VerifyHashedPassword(otpRecord,otpRecord.OtpHash,otp);

            if (result == PasswordVerificationResult.Failed)
            {
                otpRecord.FailedAttempts++;

                if (otpRecord.FailedAttempts >= 5)
                {
                    otpRecord.IsUsed = true;
                }

                await otpRepo.UpdateAsync(otpRecord);
                return false;
            }

            // OTP can only be used once
            otpRecord.IsUsed = true;
            await otpRepo.UpdateAsync(otpRecord);

            return true;
        }
    }
}
