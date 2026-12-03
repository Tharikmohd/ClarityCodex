using Claritycodex.DTOs.Student;
using Claritycodex.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Claritycodex.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize (Roles ="admin, staff")]
    public class StudentController : ControllerBase
    {
        private readonly IStudentService stdservice;
        public StudentController(IStudentService service)
        {
            stdservice = service;
        }

        [HttpPost("register")]
        public async Task<IActionResult> StudnetRegister(StudentCreateDto dto)
        {
            var result = await stdservice.CreateStudentAsync(dto);
            if (!result.success)
                return Conflict(result);
            return Ok(result);
        }

        [HttpDelete("{studentcode}")]
        public async Task<IActionResult> DeleteStudent(string studentcode)
        {
            var result = await stdservice.DeleteStudentAsync(studentcode);
            if (!result.success)
                return Conflict(result);

            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetStudent()
        {
            var result = await stdservice.GetStudentAsync();
            if(!result.success)
                return Conflict(result);

            return Ok(result);
        }

        [HttpGet("{studentcode}")]
        public async Task<IActionResult> GetByIdStudent(string studentcode)
        {
            var result = await stdservice.GetStudentByCodeAsync(studentcode);
            if (!result.success)
                return Conflict(result);

            return Ok(result);
        }

        [HttpPatch("{studentcode}")]

        public async Task<IActionResult> UpdateStudentStatus(string studentcode, StudentStatusDto dto)
        {
            var result = await stdservice.UpdateStudentStatusAsync(studentcode, dto);
            if (!result.success)
                return Conflict(result);

            return Ok(result);

        }

    }
}
