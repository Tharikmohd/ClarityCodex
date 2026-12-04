using Claritycodex.Data;
using Claritycodex.DTOs.Auth;
using Claritycodex.Interfaces.Repositories;
using Claritycodex.Interfaces.Services;
using Claritycodex.Models;
using Claritycodex.Repositories;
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
        private readonly ILogger<AuthService> logger;
        private readonly IPasswordHistoryRepository passwordHistoryRepo;
        private readonly AppDbContext dbcontext;

        public AuthService(IUserRepository urepo, IPasswordHasher<User> pwdhasher, IJwtService jwtService,
                      IPasswordOtpService pwdotpservice, IEmailService eService, ILogger<AuthService> logger,
                                      IPasswordHistoryRepository passwordHistoryRepository, AppDbContext contex)
        {
            userRepo = urepo;
            hasher = pwdhasher;
            jwt = jwtService;
            otpService = pwdotpservice;
            emailService = eService;
            this.logger = logger;
            passwordHistoryRepo = passwordHistoryRepository;
            dbcontext = contex;
        }

        public async Task<AuthResponseDto> ForgotPasswordAsync(ForgotPasswordDto dto)
        {
            var user = await userRepo.GetbyEmailAsync(dto.Email);

            // Do not reveal whether an email is registered
            if (user != null && user.IsActive)
            {
                try
                {
                    await otpService.SendOtpAsync(user.Id, user.Email, "ForgotPassword");
                }
                catch (InvalidOperationException ex)
                {
                    logger.LogInformation(
                        "Forgot password OTP request was blocked: {Message}",
                        ex.Message);
                }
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
            if (user != null && user.LockoutEnd.HasValue)
            {
                if (user.LockoutEnd.Value > DateTime.UtcNow)
                {
                    return new AuthResponseDto
                    {
                        success = false,
                        message = "Account temporarily locked. Please try again later.",
                        statusCode = 429
                    };
                }

                // Lockout period expired
                user.FailedLoginAttempts = 0;
                user.LockoutEnd = null;

                await userRepo.UpdateAsync(user);
            }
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
                user.FailedLoginAttempts++;

                if (user.FailedLoginAttempts >= 5)
                {
                    user.LockoutEnd = DateTime.UtcNow.AddMinutes(15);
                }

                await userRepo.UpdateAsync(user);

                return new AuthResponseDto
                {
                    success = false,
                    message = "Invalid email or Password"
                };
            }

            user.FailedLoginAttempts = 0;
            user.LockoutEnd = null;

            await userRepo.UpdateAsync(user);

            var token = jwt.GenerateToken(
                user.Id,
                user.Email,
                user.Fullname,
                user.role,
                user.TokenVersion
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

            bool isReused = await IsPasswordReusedAsync(user, dto.NewPassword);

            if (isReused)
            {
                return new AuthResponseDto
                {
                    success = false,
                    message = "You cannot reuse your previous 3 passwords."
                };
            }

            await using var transaction = await dbcontext.Database.BeginTransactionAsync();
            try
            {
                await SaveCurrentPasswordToHistoryAsync(user);

                // Hash the new password
                user.Password = hasher.HashPassword(user, dto.NewPassword);

                user.FailedLoginAttempts = 0;
                user.LockoutEnd = null;

                user.TokenVersion++;

                await userRepo.UpdateAsync(user);
                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();

                logger.LogError(
                    ex,
                    "Password reset transaction failed for UserId: {UserId}",
                    user.Id);

                return new AuthResponseDto
                {
                    success = false,
                    message = "Unable to reset password. Please try again."
                };
            }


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
                    message = "Current password is incorrect.",
                    statusCode = 400
                };
            }

            try
            {
                await otpService.SendOtpAsync(user.Id,user.Email,
                    "ChangePassword");
            }
            catch (InvalidOperationException ex)
            {
                return new AuthResponseDto
                {
                    success = false,
                    message = ex.Message,
                    statusCode = 429
                };
            }

            return new AuthResponseDto
            {
                success = true,
                message = "OTP sent to your registered email.",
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
                    message = "User not found or inactive.",
                    statusCode = 404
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

            bool isValid = await otpService.VerifyOtpAsync(user.Id, dto.Otp, "ChangePassword");

            if (!isValid)
            {
                return new AuthResponseDto
                {
                    success = false,
                    message = "Invalid or expired OTP."
                };
            }

            bool isReused = await IsPasswordReusedAsync(user, dto.NewPassword);

            if (isReused)
            {
                return new AuthResponseDto
                {
                    success = false,
                    message = "You cannot reuse your previous 3 passwords."
                };
            }

            await using var transaction = await dbcontext.Database.BeginTransactionAsync();
            try
            {
                await SaveCurrentPasswordToHistoryAsync(user);

                user.Password = hasher.HashPassword(user, dto.NewPassword);
                user.FailedLoginAttempts = 0;
                user.LockoutEnd = null;
                user.TokenVersion++;

                await userRepo.UpdateAsync(user);

                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();

                logger.LogError(
                    ex,
                    "Change password transaction failed for UserId: {UserId}",
                    user.Id);

                return new AuthResponseDto
                {
                    success = false,
                    message = "Unable to change password. Please try again."
                };
            }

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
                logger.LogError(ex,"Password notification email failed for UserId: {UserId}",user.Id);
            }

            return new AuthResponseDto
            {
                success = true,
                message = "Password changed successfully."
            };
        }

        private async Task<bool> IsPasswordReusedAsync(User user, string newPassword)
        {
            var history = await passwordHistoryRepo.GetRecentPasswordsAsync(user.Id, 3);

            foreach (var item in history)
            {
                var result = hasher.VerifyHashedPassword(user,item.PasswordHash,newPassword);

                if (result != PasswordVerificationResult.Failed)
                    return true;
            }

            return false;
        }

        private async Task SaveCurrentPasswordToHistoryAsync(User user)
        {
            var history = new PasswordHistory
            {
                UserId = user.Id,
                PasswordHash = user.Password,
                CreatedAt = DateTime.UtcNow
            };

            await passwordHistoryRepo.AddAsync(history);

            await passwordHistoryRepo.DeleteOldPasswordsAsync(user.Id, 3);
        }
    }
}
