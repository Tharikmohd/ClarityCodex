using Claritycodex.DTOs.Auth;
using Claritycodex.DTOs.Registration;
using Claritycodex.Interfaces.Services;
using Claritycodex.Services;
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
        private readonly IRegistrationService registrationService;

        public AuthController(IAuthService service, IDashboardService dashservice, IRegistrationService regservice)
        {
            authservice = service;
            dservice = dashservice;
            registrationService = regservice;
        }


        [HttpPost("register-request")]
        [EnableRateLimiting("OtpPolicy")]
        public async Task<IActionResult> SubmitRegistrationRequest(RegistrationRequestDto dto)
        {
            var result = await registrationService.SubmitRequestAsync(dto);

            if (!result.success)
                return BadRequest(result);

            return Ok(result);
        }

        [Authorize(Roles = "admin")]
        [HttpGet("pending-registrations")]
        public async Task<IActionResult> GetPendingRegistrations()
        {
            var result = await registrationService.GetPendingRequestsAsync();

            return Ok(result);
        }

        [Authorize(Roles = "admin")]
        [HttpPost("approve-registration")]
        [EnableRateLimiting("OtpPolicy")]
        public async Task<IActionResult> ApproveRegistration(ApproveRegistrationDto dto)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(userIdClaim, out int adminUserId))
            {
                return Unauthorized(new
                {
                    success = false,
                    message = "Invalid administrator identity."
                });
            }

            var result = await registrationService.ApproveRequestAsync(
                adminUserId, dto);

            if (!result.success)
                return BadRequest(result);

            return Ok(result);
        }

        [Authorize(Roles = "admin")]
        [HttpPost("reject-registration")]
        public async Task<IActionResult> RejectRegistration(RejectRegistrationDto dto)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(userIdClaim, out int adminUserId))
            {
                return Unauthorized(new
                {
                    success = false,
                    message = "Invalid administrator identity."
                });
            }

            var result = await registrationService.RejectRequestAsync(
                adminUserId,
                dto);

            if (!result.success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        [HttpGet("registration-history")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> GetRegistrationHistory([FromQuery] RegistrationHistoryQueryDto query)
        {
            var history = await registrationService.GetRegistrationHistoryAsync(query);

            return Ok(history);
        }

        [Authorize(Roles = "admin")]
        [HttpPost("resend-approval-otp/{requestId:int}")]
        public async Task<IActionResult> ResendApprovalOtp(int requestId)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(userIdClaim, out int adminUserId))
            {
                return Unauthorized(new
                {
                    success = false,
                    message = "Invalid administrator identity."
                });
            }

            var result = await registrationService.ResendApprovalOtpAsync(
                adminUserId,
                requestId);

            if (!result.success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        [HttpPost("login")]
        [EnableRateLimiting("LoginPolicy")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var result = await authservice.LoginAsync(dto);

            if (!result.success)
            {
                return StatusCode(result.statusCode ?? StatusCodes.Status401Unauthorized,result);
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
