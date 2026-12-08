using Claritycodex.DTOs.Staff;
using Claritycodex.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Claritycodex.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "admin")]
    public class StaffController : ControllerBase
    {
        private readonly IStaffService staffservice;

        public StaffController(IStaffService service)
        {
            staffservice = service;
        }

        [HttpPost("register")]
        public async Task<IActionResult> RegisterStaff(StaffCreateDto dto)
        {
            var result = await staffservice.RegisterStaffAsync(dto);

            if (!result.success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAllStaff()
        {
            var result = await staffservice.GetAllStaffAsync();

            if (!result.success)
                return NotFound(result);

            return Ok(result);
        }

        [HttpGet("{staffcode}")]
        public async Task<IActionResult> GetStaffByCode(string staffcode)
        {
            var result = await staffservice.GetStaffByCodeAsync(staffcode);

            if (!result.success)
                return NotFound(result);

            return Ok(result);
        }

        [HttpPut("update/{staffcode}")]
        public async Task<IActionResult> UpdateStaff(string staffcode, StaffUpdateDto dto)
        {
            var result = await staffservice.UpdateStaffAsync(staffcode, dto);

            if (!result.success)
                return NotFound(result);

            return Ok(result);
        }

        [HttpPatch("status/{staffcode}")]
        public async Task<IActionResult> UpdateStaffStatus(string staffcode, StaffStatusUpdateDto dto)
        {
            var result = await staffservice.UpdateStaffStatusAsync(staffcode, dto);

            if (!result.success)
                return NotFound(result);

            return Ok(result);
        }

        [HttpDelete("delete/{staffcode}")]
        public async Task<IActionResult> DeleteStaff(string staffcode)
        {
            var result = await staffservice.DeleteStaffAsync(staffcode);

            if (!result.success)
                return NotFound(result);

            return Ok(result);
        }
    }
}