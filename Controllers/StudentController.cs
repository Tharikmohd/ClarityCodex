
using Claritycodex.DTOs.Student;
using Claritycodex.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Claritycodex.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "admin, staff")]
    public class StudentController : ControllerBase
    {
        private readonly IStudentService stdservice;

        public StudentController(IStudentService service)
        {
            stdservice = service;
        }

        // GET LOGGED-IN USER ID
        private int GetUserId()
        {
            return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        }

        // CHECK ADMIN ROLE
        private bool IsAdmin()
        {
            return User.IsInRole("admin");
        }

        // CREATE STUDENT
        [HttpPost("register")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> StudentRegister(StudentCreateDto dto)
        {
            var result = await stdservice.CreateStudentAsync(dto);

            if (!result.success)
                return Conflict(result);

            return Ok(result);
        }

        // DELETE STUDENT
        [HttpDelete("{studentcode}")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> DeleteStudent(string studentcode)
        {
            var result = await stdservice.DeleteStudentAsync(
                studentcode, GetUserId(), IsAdmin());

            if (!result.success)
                return Conflict(result);

            return Ok(result);
        }

        // GET ALL STUDENTS
        [HttpGet]
        public async Task<IActionResult> GetStudent()
        {
            var result = await stdservice.GetStudentAsync(
                GetUserId(), IsAdmin());

            if (!result.success)
                return NotFound(result);

            return Ok(result);
        }

        // GET STUDENT BY CODE
        [HttpGet("{studentcode}")]
        public async Task<IActionResult> GetByIdStudent(string studentcode)
        {
            var result = await stdservice.GetStudentByCodeAsync(
                studentcode, GetUserId(), IsAdmin());

            if (!result.success)
                return NotFound(result);

            return Ok(result);
        }

        // UPDATE STUDENT STATUS
        [HttpPatch("{studentcode}")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> UpdateStudentStatus(
            string studentcode, StudentStatusDto dto)
        {
            var result = await stdservice.UpdateStudentStatusAsync(
                studentcode, dto, GetUserId(), IsAdmin());

            if (!result.success)
                return NotFound(result);

            return Ok(result);
        }
    }
}
