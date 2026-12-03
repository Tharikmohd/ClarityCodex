using Claritycodex.DTOs.Attendance;
using Claritycodex.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Claritycodex.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    
    public class AttendanceController : ControllerBase
    {
        private readonly IAttendanceService atdservice;
        public AttendanceController(IAttendanceService service)
        {
            atdservice = service;
        }

        [HttpPost]
        [Authorize(Roles = "admin, staff")]
        public async Task<IActionResult> CreateAttendance(AttendanceCreateDto dto)
        {
            var result = await atdservice.MarkAttendanceAsync(dto);
            if (!result.success)
                return Conflict(result);

            return Ok(result);
        }

        [HttpGet]
        [Authorize(Roles = "admin, staff")]
        public async Task<IActionResult> GetAttendance()
        {
            var result = await atdservice.GetAttendanceAsync();

            return Ok(result);

        }

        [HttpGet("student/{studentcode}")]
        [Authorize(Roles = "admin, staff")]

        public async Task<IActionResult> GetAttendanceByStudentCode(string studentcode)
        {
            var result = await atdservice.GetAttendanceByStudentCodeAsync(studentcode);
            return Ok(result);

        }

        [HttpGet("date/{date}")]
        [Authorize(Roles = "admin, staff")]
        public async Task<IActionResult> GetAttendanceByDate(DateOnly date)
        {
            var result = await atdservice.GetAttendanceByDateAsync(date);
            return Ok(result);
        }

        [HttpGet("student/{studentcode}/date/{date}")]
        [Authorize(Roles = "admin, staff")]
        public async Task<IActionResult> GetAttendanceByStdcodeDate(string studentcode, DateOnly date)
        {
            var result = await atdservice.GetAttendanceByDateStudentAsync(studentcode, date);

            if (result == null)
                return NotFound("Attendance record not found");

            return Ok(result);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "admin, staff")]
        public async Task<IActionResult> UpdateAttendance(int id, AttendanceUpdateDto dto)
        {
            var result = await atdservice.UpdateAttendanceAsync(id, dto);
            if (!result.success)
                return Conflict(result);

            return Ok(result);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "admin, staff")]
        public async Task<IActionResult> DeleteAttendance(int id)
        {
            var result = await atdservice.DeleteAttendanceAsync(id);
            if (!result.success)
                return Conflict(result);

            return Ok(result);
        }

        [HttpGet("my-children")]
        [Authorize(Roles = "Parent")]
        public async Task<IActionResult> ChildrenAttendance()
        {
            var userid = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var result = await atdservice.GetAttendanceByParentUserIdAsync(userid);

            return Ok(result);
        }
        

    }
}
