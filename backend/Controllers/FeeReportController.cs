using Claritycodex.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Claritycodex.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "admin, staff")]
    public class FeeReportController : ControllerBase
    {
        private readonly IFeeReportService feereportservice;

        public FeeReportController(IFeeReportService service)
        {
            feereportservice = service;
        }

        [HttpGet("daily")]
        public async Task<IActionResult> GetDailyCollection([FromQuery] DateOnly date)
        {
            var report = await feereportservice.GetDailyCollectionAsync(date);

            return Ok(report);
        }

        [HttpGet("monthly")]
        public async Task<IActionResult> GetMonthlyCollection([FromQuery] int year,[FromQuery] int month)
         {
            var report = await feereportservice.GetMonthlyCollectionAsync(year, month);

            return Ok(report);
        }

        [HttpGet("yearly")]
        public async Task<IActionResult> GetYearlyCollection([FromQuery] int year)
        {
            var report = await feereportservice.GetYearlyCollectionAsync(year);

            return Ok(report);
        }

        [HttpGet("payment-method")]
        public async Task<IActionResult> GetPaymentMethodReport()
        {
            var report = await feereportservice.GetPaymentMethodReportAsync();

            return Ok(report);
        }

        [HttpGet("monthly-comparison")]
        public async Task<IActionResult> GetMonthlyCollectionComparison(int year)
        {
            var report = await feereportservice
                .GetMonthlyCollectionComparisonAsync(year);

            return Ok(report);
        }
    }
}