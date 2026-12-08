using Claritycodex.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Claritycodex.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "admin, staff")]
    public class FeeDashboardController : ControllerBase
    {
        private readonly IFeeDashboardService feedashservice;

        public FeeDashboardController(IFeeDashboardService service)
        {
            feedashservice = service;
        }

        [HttpGet("summary")]
        public async Task<IActionResult> GetDashboardSummary()
        {
            var summary = await feedashservice.GetDashboardSummaryAsync();

            return Ok(summary);
        }
    }
}