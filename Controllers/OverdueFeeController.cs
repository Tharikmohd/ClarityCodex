using Claritycodex.Interfaces.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Claritycodex.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OverdueFeeController : ControllerBase
    {
        private readonly IOverdueFeeService overdueservice;
        public OverdueFeeController(IOverdueFeeService service)
        {
            overdueservice = service;
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetOverdueFees()
        {
            var overdue = await overdueservice.GetOverdueFeesAsync();

            return Ok(overdue);
        }

    }
}
