using Claritycodex.DTOs.TestResults;
using Claritycodex.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Claritycodex.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "admin,staff")]
    public class TestResultController : ControllerBase
    {
        private readonly ITestResultService testservice;
        public TestResultController(ITestResultService service)
        {
            testservice = service;
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateTestResult(TestResultCreateDto dto)
        {
            var result = await testservice.AddResultAsync(dto);
            if (!result.success)
                return Conflict(result);

            return Ok(result);
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetResult()
        {
            var result = await testservice.GetAllResultsAsync();
            
            return Ok(result);

        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetResultById(int id)
        {
            var result = await testservice.GetResultByIdAsync(id);
            if (result == null)
            {
                return NotFound(new { message = "Test result not found" });
            }


            return Ok(result);

        }

        [HttpGet("test/{testcode}")]
        public async Task<IActionResult> GetResultByTestCode(string testcode)
        {
            var result = await testservice.GetResultsByTestCodeAsync(testcode);

            return Ok(result);
        }
        [HttpGet("student/{studentcode}")]
        public async Task<IActionResult> GetResultByStudentcode(string studentcode)
        {
            var result = await testservice.GetResultsByStudentCodeAsync(studentcode);

            return Ok(result);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateResult(int id, TestResultCreateDto dto)
        {
            var result = await testservice.UpdateResultAsync(id, dto);
            if (!result.success)
                return Conflict(result);

            return Ok(result);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteResult(int id)
        {
            var result = await testservice.DeleteResultAsync(id);
            if (!result.success)
                return Conflict(result);

            return Ok(result);
        }
        


    }
}
