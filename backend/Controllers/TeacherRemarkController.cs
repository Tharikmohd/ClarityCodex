using Claritycodex.DTOs.TeacherRemark;
using Claritycodex.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Claritycodex.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeacherRemarkController : ControllerBase
    {
        private readonly ITeacherRemarkService remarkService;

        public TeacherRemarkController(ITeacherRemarkService service)
        {
            remarkService = service;
        }

        [HttpPost("create")]
        [Authorize(Roles = "admin,staff")]
        public async Task<IActionResult> CreateRemark(TeacherRemarkCreateDto dto)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var role = User.FindFirstValue(ClaimTypes.Role)!;

            var result = await remarkService.CreateRemarkAsync(userId, role, dto);

            if (!result.success)
                return Conflict(result);

            return Ok(result);
        }

        [HttpGet("student/{studentId:int}")]
        [Authorize(Roles = "admin,staff")]
        public async Task<IActionResult> GetRemarksByStudentAndMonth(int studentId,[FromQuery] int month,[FromQuery] int year)
        {
            if (month < 1 || month > 12 || year < 2020 || year > 2100)
                return BadRequest(new
                {
                    message = "Invalid month or year"
                });

            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var role = User.FindFirstValue(ClaimTypes.Role)!;

            var result = await remarkService.GetByStudentAndMonthAsync(userId, role, studentId, month, year);

            return Ok(result);
        }
    }
}