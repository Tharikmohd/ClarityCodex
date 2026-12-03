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

        public AuthService(IUserRepository urepo, IPasswordHasher<User> pwdhasher, IJwtService jwtService)
        {
            userRepo = urepo;
            hasher = pwdhasher;
            jwt = jwtService;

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
    }
}
