using Claritycodex.DTOs.Fee;
using Claritycodex.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Claritycodex.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FeeController : ControllerBase
    {
        private readonly IFeeService feeservice;
        public FeeController(IFeeService fservice)
        {
            feeservice = fservice;
        }

        [HttpPost("create")]
        [Authorize(Roles=("admin,staff"))]
        public async Task<IActionResult> CreateFee(FeeCreateDto dto)
        {
            var result = await feeservice.CreateAsync(dto);
            if (!result.success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("all")]
        [Authorize(Roles ="admin,staff")]
        public async Task<IActionResult> GetAllFee()
        {
            var result = await feeservice.GetAllAsync();
            
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        public async Task <IActionResult> GetFeeById(int id)
        {
            var result = await feeservice.GetFeeByIdAsync(id);
            if (result == null)
                return NotFound(new { message = "Fee record not found" });

            return Ok(result);
        }
        [HttpGet("student/{studentcode}")]
        [Authorize(Roles ="admin,staff")]
        public async Task<IActionResult> GetFeebyStudnetcode(string studentcode)
        {
            var result = await feeservice.GetFeeByStudentcode(studentcode);

            return Ok(result);

        }

        [HttpPut("{id:int}")]
        [Authorize(Roles ="admin,staff")]
        public async Task <IActionResult> UpdateFee(int id, FeeCreateDto dto)
        {
            var result = await feeservice.UpdateFeeAsync(id, dto);
            if (!result.success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles ="admin,staff")]
        public async Task <IActionResult> DeleteFee(int id)
        {
            var result = await feeservice.DeleteFeeAsync(id);
            if (!result.success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("parent/all")]
        [Authorize(Roles ="Parent")]
        public async Task <IActionResult> ParentGetFee()
        {
            var userid = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var result = await feeservice.GetFeeByParentUserIdAsync(userid);
            if (result == null)
                return Conflict(result);

            return Ok(result);

        }

        [HttpGet("parent/student/{studentcode}")]
        [Authorize(Roles ="Parent")]
        public async Task <IActionResult> ParentGetFeeByStudentcode(string studentcode)
        {
            var userid = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var result = await feeservice.GetFeeByParentByStdCodeAsync(userid,studentcode);
            if (result == null)
                return Conflict(result);

            return Ok(result);
        }



        
    }
}
