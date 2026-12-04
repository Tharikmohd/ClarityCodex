using Claritycodex.DTOs.Auth;
using Claritycodex.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Security.Claims;

namespace Claritycodex.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {

        private readonly IAuthService authservice;
        private readonly IDashboardService dservice;

        public AuthController(IAuthService service, IDashboardService dashservice)
        {
            authservice = service;
            dservice = dashservice;
        }

        [HttpPost("register")]

        public async Task<IActionResult> Register(RegisterDto dto)
        {
            var result = await authservice.RegistrationAsync(dto);
            if (!result.success)
                return Unauthorized(result);

            return Ok(result);
        }

        [HttpPost("login")]
        [EnableRateLimiting("LoginPolicy")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var result = await authservice.LoginAsync(dto);

            if (!result.success)
            {
                return StatusCode(
                    result.statusCode ?? StatusCodes.Status401Unauthorized,
                    result
                );
            }

            return Ok(result);
        }

        [HttpGet("dashboard")]
        public async Task<IActionResult> Dashboard()
        {
            var result = await dservice.Summary();

            return Ok(result);
        }

        [HttpPost("forgot-password")]
        [EnableRateLimiting("OtpPolicy")]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordDto dto)
        {
            var result = await authservice.ForgotPasswordAsync(dto);


            return Ok(result);
        }

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword(ResetPasswordDto dto)
        {
            var result = await authservice.ResetPasswordAsync(dto);

            if (!result.success)
                return BadRequest(result);

            return Ok(result);
        }
        [Authorize]
        [HttpPost("change-password/request-otp")]
        [EnableRateLimiting("OtpPolicy")]
        public async Task<IActionResult> RequestChangePasswordOtp(ChangePasswordRequestDto dto)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var result = await authservice.RequestChangePasswordOtpAsync(userId, dto);
            if (!result.success)
            {
                return StatusCode(
                    result.statusCode ?? StatusCodes.Status400BadRequest,
                    result);
            }

            return Ok(result);
        }

        [Authorize]
        [HttpPost("change-password/verify-otp")]
        public async Task<IActionResult> ConfirmChangePassword(ChangePasswordDto dto)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var result = await authservice.ConfirmChangePasswordAsync(userId, dto);

            if (!result.success)
                return BadRequest(result);

            return Ok(result);
        }

    }
}
