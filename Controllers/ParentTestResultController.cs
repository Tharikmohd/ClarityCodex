using Claritycodex.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Claritycodex.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Parent")]
    public class ParentTestResultController : ControllerBase
    {
        private readonly ITestResultService testresult;
        private readonly IStudentPerformanceService stdperform;

        public ParentTestResultController(ITestResultService service, IStudentPerformanceService stdservice)
        {
            testresult = service;
            stdperform = stdservice;
        }

        [HttpGet("my-children")]
        public async Task<IActionResult> ChildrenTestMarks()
        {
            var userid = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var result = await testresult.GetResultsByParentUserIdAsync(userid);

            if (result.Count == 0)
            {
                return NotFound(new { message = "No test results found for your children" });
            }

            return Ok(result);
        }

        [HttpGet("my-children/{studentcode}/performance")]
        public async Task<IActionResult> GetChildrenPerformace(string studentcode)
        {
            var userid = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var result = await stdperform.GetStudentPerformanceAsync(userid, studentcode);

            if (result == null)
                return NotFound(new { message = "Student not found or not linked to your account" });

            return Ok(result);
        }
    }
}