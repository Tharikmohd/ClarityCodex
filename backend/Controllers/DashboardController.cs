using Claritycodex.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Claritycodex.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardController : ControllerBase
    {
        private readonly IDashboardService dashboard;

        public DashboardController(IDashboardService dservice)
        {
            dashboard = dservice;
        }
        [HttpGet("admin")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> AdminDashboard()
        {
            var result = await dashboard.GetAdminDashboardAsync();
            return Ok(result);
        }


        [HttpGet("staff/student-statistics")]
        [Authorize(Roles = "staff")]
        public async Task<IActionResult> GetStaffStudentStatistics()
        {
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdClaim, out var userId))
            {
                return Unauthorized("Invalid user identity.");
            }

            var result = await dashboard.GetStaffStudentStatisticsAsync(userId);

            return Ok(result);
        }


        [HttpGet("parent")]
        [Authorize(Roles = "Parent")]
        public async Task<IActionResult> StudentDashboard()
        {
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdClaim, out var userId))
            {
                return Unauthorized(new
                {
                    success = false,
                    message = "Invalid user token."
                });
            }

            var result = await dashboard.ParentDashboardAsync(userId);

            return Ok(result);
        }

        [HttpGet("financial")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> FinancialDashboard()
        {
            var result = await dashboard.GetFinancialDashboardAsync();

            return Ok(result);
        }

        [HttpGet("monthly-financial")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> GetMonthlyFinancialReport(int year)
        {
            var result = await dashboard.GetMonthlyFinancialReportAsync(year);

            return Ok(result);
        }

        [HttpGet("recent-payments")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> GetRecentFeePayments()
        {
            var result = await dashboard.GetRecentFeePaymentsAsync();

            return Ok(result);
        }

        [HttpGet("student-outstanding-fees")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> GetStudentOutstandingFees()
        {
            var result = await dashboard.GetStudentOutstandingFeesAsync();

            return Ok(result);
        }

        [HttpGet("recent-expenses")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> GetRecentExpenses()
        {
            var result = await dashboard.GetRecentExpensesAsync();
            return Ok(result);
        }

        [HttpGet("student-statistics")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> GetStudentStatistics()
        {
            var result = await dashboard.GetStudentStatisticsAsync();
            return Ok(result);
        }

        [HttpGet("attendance-statistics")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> GetAttendanceStatistics(DateOnly? date)
        {
            var selectedDate = date ?? DateOnly.FromDateTime(DateTime.Today);

            var result = await dashboard.GetAttendanceStatisticsAsync(selectedDate);

            return Ok(result);
        }

        [HttpGet("class-wise-students")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> GetClassWiseStudentStatistics()
        {
            var result = await dashboard.GetClassWiseStudentStatisticsAsync();
            return Ok(result);
        }

        [HttpGet("attendance-trend")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> GetDailyAttendanceTrend(DateOnly startDate, DateOnly endDate)
        {
            var result = await dashboard.GetDailyAttendanceTrendAsync(
                startDate, endDate);

            return Ok(result);
        }

        [HttpGet("student-attendance-ranking")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> GetStudentAttendanceRanking()
        {
            var result = await dashboard.GetStudentAttendanceRankingAsync();
            return Ok(result);
        }

        [HttpGet("fee-collection-trend")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> GetMonthlyFeeCollectionTrend(int year)
        {
            var result = await dashboard.GetMonthlyFeeCollectionTrendAsync(year);
            return Ok(result);
        }

        [HttpGet("expense-trend")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> GetMonthlyExpenseTrend(int year)
        {
            var result = await dashboard.GetMonthlyExpenseTrendAsync(year);
            return Ok(result);
        }

        [HttpGet("overview")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> GetDashboardOverview()
        {
            var result = await dashboard.GetDashboardOverviewAsync();
            return Ok(result);
        }

        [HttpGet("staff/attendance-statistics")]
        [Authorize(Roles = "staff")]
        public async Task<IActionResult> GetStaffAttendanceStatistics([FromQuery] DateOnly? date)
        {
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdClaim, out var userId))
            {
                return Unauthorized("Invalid user identity.");
            }

            var selectedDate = date ?? DateOnly.FromDateTime(DateTime.Today);

            var result = await dashboard.GetStaffAttendanceStatisticsAsync(userId, selectedDate);

            return Ok(result);
        }

        [HttpGet("staff/class-wise-students")]
        [Authorize(Roles = "staff")]
        public async Task<IActionResult> GetStaffClassWiseStudents()
        {
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdClaim, out var userId))
            {
                return Unauthorized("Invalid user identity.");
            }

            var result = await dashboard.GetStaffClassWiseStudentStatisticsAsync(userId);

            return Ok(result);
        }

        [HttpGet("staff/attendance-trend")]
        [Authorize(Roles = "staff")]
        public async Task<IActionResult> GetStaffDailyAttendanceTrend([FromQuery] DateOnly startDate,[FromQuery] DateOnly endDate)
        {
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdClaim, out var userId))
            {
                return Unauthorized("Invalid user identity.");
            }

            if (startDate > endDate)
            {
                return BadRequest("Start date cannot be later than end date.");
            }

            var result = await dashboard.GetStaffDailyAttendanceTrendAsync(
                userId, startDate, endDate);

            return Ok(result);
        }

        [HttpGet("staff/student-attendance-ranking")]
        [Authorize(Roles = "staff")]
        public async Task<IActionResult> GetStaffStudentAttendanceRanking()
        {
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdClaim, out var userId))
            {
                return Unauthorized("Invalid user identity.");
            }

            var result = await dashboard.GetStaffStudentAttendanceRankingAsync(userId);

            return Ok(result);
        }
    }
}
