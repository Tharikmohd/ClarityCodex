using Claritycodex.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Claritycodex.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "admin, staff")]
    public class ExpenseReportController : ControllerBase
    {
        private readonly IExpenseService expenseservice;

        public ExpenseReportController(IExpenseService service)
        {
            expenseservice = service;
        }

        [HttpGet("daily")]
        public async Task<IActionResult> GetDailyExpenseReport(DateOnly date)
        {
            var report = await expenseservice.GetDailyExpenseReportAsync(date);
            return Ok(report);
        }

        [HttpGet("monthly")]
        public async Task<IActionResult> GetMonthlyExpenseReport(int year, int month)
        {
            var report = await expenseservice.GetMonthlyExpenseReportAsync(year, month);
            return Ok(report);
        }

        [HttpGet("yearly")]
        public async Task<IActionResult> GetYearlyExpenseReport(int year)
        {
            var report = await expenseservice.GetYearlyExpenseReportAsync(year);
            return Ok(report);
        }

        [HttpGet("category-wise")]
        public async Task<IActionResult> GetCategoryWiseExpenseReport()
        {
            var report = await expenseservice.GetCategoryWiseExpenseReportAsync();

            return Ok(report);
        }

        [HttpGet("net-income/daily")]
        public async Task<IActionResult> GetDailyNetIncome(DateOnly date)
        {
            var report = await expenseservice.GetDailyNetIncomeAsync(date);
            return Ok(report);
        }

        [HttpGet("net-income/monthly")]
        public async Task<IActionResult> GetMonthlyNetIncome(int year, int month)
        {
            var report = await expenseservice.GetMonthlyNetIncomeAsync(year, month);
            return Ok(report);
        }

        [HttpGet("net-income/yearly")]
        public async Task<IActionResult> GetYearlyNetIncome(int year)
        {
            var report = await expenseservice.GetYearlyNetIncomeAsync(year);
            return Ok(report);
        }
    }
}