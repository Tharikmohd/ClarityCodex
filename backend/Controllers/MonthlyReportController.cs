
using Claritycodex.DTOs.MonthlyReport;
using Claritycodex.Interfaces.Services;
using Claritycodex.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Claritycodex.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MonthlyReportController : ControllerBase
    {
        private readonly IMonthlyReportService reportService;

        public MonthlyReportController(IMonthlyReportService service)
        {
            reportService = service;
        }

        // Admin publishes or republishes a monthly report
        [HttpPost("publish")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> PublishMonthlyReport(MonthlyReportPublishDto dto)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var result = await reportService.PublishMonthlyReportAsync(userId, dto);

            if (!result.success)
                return Conflict(result);

            return Ok(result);
        }

        // Admin, Staff and Parent view one student's report
        [HttpGet("student/{studentId:int}")]
        [Authorize(Roles = "admin,staff,Parent")]
        public async Task<IActionResult> GetMonthlyReport(int studentId,[FromQuery] int month,[FromQuery] int year)
        {
            if (month < 1 || month > 12 ||
                year < 2020 || year > 2100)
            {
                return BadRequest(new
                {
                    message = "Invalid month or year"
                });
            }

            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var role = User.FindFirstValue(ClaimTypes.Role)!;

            var result = await reportService.GetMonthlyReportAsync(userId, role, studentId, month, year);

            if (result == null)
                return NotFound(new
                {
                    message = "Monthly report not found or you are not authorized to access it"
                });

            return Ok(result);
        }

        // Filter reports by class, month and year
        [HttpGet("filter")]
        [Authorize(Roles = "admin,staff,Parent")]
        public async Task<IActionResult> GetMonthlyReports([FromQuery] string? className,[FromQuery] int month,[FromQuery] int year)
        {
            if (month < 1 || month > 12 ||
                year < 2020 || year > 2100)
            {
                return BadRequest(new
                {
                    message = "Invalid month or year"
                });
            }

            var userId = int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var role = User.FindFirstValue(ClaimTypes.Role)!;

            var result = await reportService.GetMonthlyReportsAsync(
                userId, role, className, month, year);

            return Ok(result);
        }

        [HttpGet("download/{studentId:int}")]
        [Authorize(Roles = "admin,staff,Parent")]
        public async Task<IActionResult> DownloadMonthlyReport(int studentId,[FromQuery] int month,[FromQuery] int year)
        {
            if (month < 1 || month > 12 ||
                year < 2020 || year > 2100)
            {
                return BadRequest(new
                {
                    message = "Invalid month or year"
                });
            }

            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var role = User.FindFirstValue(ClaimTypes.Role)!;

            var report = await reportService.GetMonthlyReportAsync(userId, role, studentId, month, year);

            if (report == null)
            {
                return NotFound(new
                {
                    message = "Monthly report not found or you are not authorized to access it"
                });
            }

            byte[] pdf = MonthlyReportPdfGenerator.Generate(report);

            string fileName = $"MonthlyReport_{report.StudentCode}_{month}_{year}.pdf";

            return File(pdf, "application/pdf", fileName);
        }
    }
}
