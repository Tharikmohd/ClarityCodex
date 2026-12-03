using Claritycodex.DTOs.Test;
using Claritycodex.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Claritycodex.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize (Roles = "admin,staff")]
    public class TestController : ControllerBase
    {
        private readonly ITestService testservice;
        public TestController(ITestService service)
        {
            testservice = service;
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateTest(TestCreateDto dto)
        {
            var result = await testservice.CreateTestAsync(dto);
            if (!result.success)
                return Conflict(result);

            return Ok(result);
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAllTest()
        {
            var result = await testservice.GetAllTestAsync();
            return Ok(result);
        }

        [HttpGet("test/{id:int}")]
        public async Task<IActionResult> GetTestById(int id)
        {
            var result = await testservice.GetTestByIdAsync(id);

            if (result == null)
                return NotFound(new { message = "Test not found" });

            return Ok(result);
        }

        [HttpGet("{testcode}")]
        public async Task<IActionResult> GetTestByTestcode(string testcode)
        {
            var result = await testservice.GetTestByTestcodeAsync(testcode);

            if (result == null)
                return NotFound(new { message = "Test not found" });

            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTest (int id, TestCreateDto dto)
        {
            var result = await testservice.UpdateTestAsync(id, dto);
            if (!result.success)
                return Conflict(result);

            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTest(int id)
        {
            var result = await testservice.DeleteTestAsync(id);
            if (!result.success)
                return Conflict(result);

            return Ok(result);

        }

    }
}
