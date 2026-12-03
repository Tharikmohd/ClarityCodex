using Claritycodex.Data;
using Claritycodex.DTOs.Auth;
using Claritycodex.Interfaces.Repositories;
using Claritycodex.Interfaces.Services;
using Claritycodex.Models;
using Microsoft.AspNetCore.Identity;

namespace Claritycodex.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository userRepo;
        private readonly IPasswordHasher<User> hasher;
        private readonly IJwtService jwt;
        private readonly IPasswordOtpService otpService;
        private readonly IEmailService emailService;

        public AuthService(IUserRepository urepo, IPasswordHasher<User> pwdhasher, IJwtService jwtService,
                                               IPasswordOtpService pwdotpservice, IEmailService eService)
        {
            userRepo = urepo;
            hasher = pwdhasher;
            jwt = jwtService;
            otpService = pwdotpservice;
            emailService = eService;
        }

        public async Task<AuthResponseDto> ForgotPasswordAsync(ForgotPasswordDto dto)
        {
            var user = await userRepo.GetbyEmailAsync(dto.Email);

            // Do not reveal whether an email is registered
            if (user != null && user.IsActive)
            {
                await otpService.SendOtpAsync(user.Id,user.Email,"ForgotPassword");
            }

            return new AuthResponseDto
            {
                success = true,
                message = "If the email is registered, an OTP will be sent."
            };

        }

        public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
        {
            var user = await userRepo.GetbyEmailAsync(dto.email);
            if (user == null)
                return new AuthResponseDto
                {
                    success = false,
                    message = "Invalid email or Password"
                };

            if (!user.IsActive)
            {
                return new AuthResponseDto
                {
                    success = false,
                    message = "Your account has been deactivated. Please contact the administrator."
                };
            }

            var pwd = hasher.VerifyHashedPassword(user, user.Password, dto.password);

            if (pwd == PasswordVerificationResult.Failed)
            {
                return new AuthResponseDto
                {
                    success = false,
                    message = "Invalid email or Password"
                };
            }

            var token = jwt.GenerateToken(
                user.Id,
                user.Email,
                user.Fullname,
                user.role
                );

            return new AuthResponseDto
            {
                success = true,
                message = "Login Successful",
                user_id = user.Id,
                name = user.Fullname,
                email = user.Email,
                role = user.role,
                token = token
            };

        }

        public async Task<AuthResponseDto> RegistrationAsync(RegisterDto dto)
        {
            bool usernameexist = await userRepo.usernameexistsAsync(dto.username);

            if (usernameexist)
            {
                return new AuthResponseDto
                {
                    success = false,
                    message = "Username already exist"

                };
            }

            bool emailexists = await userRepo.emailexistsAsync(dto.email);

            if (emailexists)
            {
                return new AuthResponseDto
                {
                    success = false,
                    message = "Email already registered"

                };
            }

            var user = new User
            {
                Username = dto.username,
                Email = dto.email,
                Fullname = dto.fullname,
                role = dto.role
            };

            user.Password = hasher.HashPassword(user, dto.password);

            await userRepo.AddAsync(user);

            return new AuthResponseDto
            {
                success = true,
                message = "Registered Successfully",
                user_id = user.Id,
                name = user.Fullname,
                email = user.Email,
                role = user.role
            };


        }

        public async Task<AuthResponseDto> ResetPasswordAsync(ResetPasswordDto dto)
        {
            var user = await userRepo.GetbyEmailAsync(dto.Email);

            if (user == null || !user.IsActive)
            {
                return new AuthResponseDto
                {
                    success = false,
                    message = "Invalid request"
                };
            }

            // Verify OTP
            bool isValid = await otpService.VerifyOtpAsync(user.Id,dto.Otp,"ForgotPassword");

            if (!isValid)
            {
                return new AuthResponseDto
                {
                    success = false,
                    message = "Invalid or expired OTP"
                };
            }

            // Hash the new password
            user.Password = hasher.HashPassword(user, dto.NewPassword);

            await userRepo.UpdateAsync(user);

            return new AuthResponseDto
            {
                success = true,
                message = "Password reset successfully. Please login again."
            };
        }

        public async Task<AuthResponseDto> RequestChangePasswordOtpAsync(int userId, ChangePasswordRequestDto dto)
        {
            var user = await userRepo.GetByIdAsync(userId);

            if (user == null || !user.IsActive)
            {
                return new AuthResponseDto
                {
                    success = false,
                    message = "User not found or inactive."
                };
            }

            var passwordResult = hasher.VerifyHashedPassword(
                user, user.Password, dto.CurrentPassword);

            if (passwordResult == PasswordVerificationResult.Failed)
            {
                return new AuthResponseDto
                {
                    success = false,
                    message = "Current password is incorrect."
                };
            }

            await otpService.SendOtpAsync(
                user.Id, user.Email, "ChangePassword");

            return new AuthResponseDto
            {
                success = true,
                message = "OTP sent to your registered email."
            };
        }

        public async Task<AuthResponseDto> ConfirmChangePasswordAsync(int userId, ChangePasswordDto dto)
        {
            var user = await userRepo.GetByIdAsync(userId);

            if (user == null || !user.IsActive)
            {
                return new AuthResponseDto
                {
                    success = false,
                    message = "User not found or inactive."
                };
            }
            var passwordResult = hasher.VerifyHashedPassword(user, user.Password, dto.NewPassword);

            if (passwordResult != PasswordVerificationResult.Failed)
            {
                return new AuthResponseDto
                {
                    success = false,
                    message = "New password cannot be the same as your current password."
                };
            }

            bool isValid = await otpService.VerifyOtpAsync(
                user.Id, dto.Otp, "ChangePassword");

            if (!isValid)
            {
                return new AuthResponseDto
                {
                    success = false,
                    message = "Invalid or expired OTP."
                };
            }

            user.Password = hasher.HashPassword(user, dto.NewPassword);

            await userRepo.UpdateAsync(user);

            try
            {
                await emailService.SendEmailAsync(
                    user.Email,
                    "Claritycodex - Password Changed",
                    "<h3>Password Changed Successfully</h3>" +
                    "<p>Your account password has been changed successfully.</p>" +
                    "<p>If you did not make this change, please contact the administrator immediately.</p>"
                );
            }
            catch (Exception ex)
            {
                // Log the email failure; do not undo the password change.
                Console.WriteLine($"Password notification email failed: {ex.Message}");
            }

            return new AuthResponseDto
            {
                success = true,
                message = "Password changed successfully."
            };
        }
    }
}
