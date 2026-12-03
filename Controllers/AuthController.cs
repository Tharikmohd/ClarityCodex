using Claritycodex.DTOs.Auth;
using Claritycodex.Interfaces.Services;
using Claritycodex.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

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
                return Conflict(result);

            return Ok(result);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var result = await authservice.LoginAsync(dto);

            if (!result.success)
                return Unauthorized(result);

            return Ok(result);
        }

        [HttpGet("dashboard")]
        public async Task<IActionResult> Dashboard()
        {
            var result = await dservice.Summary();

            return Ok(result);
        }

    }
}
