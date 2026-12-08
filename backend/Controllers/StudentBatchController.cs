
using Claritycodex.DTOs.StudentBatch;
using Claritycodex.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Claritycodex.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "admin")]
    public class StudentBatchController : ControllerBase
    {
        private readonly IStudentBatchService batchservice;

        public StudentBatchController(IStudentBatchService service)
        {
            batchservice = service;
        }

        // ASSIGN STUDENT TO BATCH
        [HttpPost("assign")]
        public async Task<IActionResult> AssignStudent(StudentBatchCreateDto dto)
        {
            var result = await batchservice.AssignStudentAsync(dto);

            return result.success
                ? Ok(result)
                : BadRequest(result);
        }

        // GET ALL ASSIGNMENTS
        [HttpGet("all")]
        public async Task<IActionResult> GetAllAssignments()
        {
            var result = await batchservice.GetAllAssignmentsAsync();

            return Ok(result);
        }

        // GET STUDENT ASSIGNMENTS
        [HttpGet("student/{studentCode}")]
        public async Task<IActionResult> GetStudentAssignments(string studentCode)
        {
            var result = await batchservice.GetStudentAssignmentsAsync(studentCode);

            return result.success
                ? Ok(result)
                : NotFound(result);
        }

        // GET BATCH ASSIGNMENTS
        [HttpGet("batch/{batchCode}")]
        public async Task<IActionResult> GetBatchAssignments(string batchCode)
        {
            var result = await batchservice.GetBatchAssignmentsAsync( batchCode);

            return result.success
                ? Ok(result)
                : NotFound(result);
        }

        // REMOVE STUDENT FROM BATCH
        [HttpPatch("remove/{studentCode}/{batchCode}")]
        public async Task<IActionResult> RemoveStudentFromBatch(string studentCode, string batchCode)
        {
            var result = await batchservice.RemoveStudentFromBatchAsync(studentCode, batchCode);

            return result.success
                ? Ok(result)
                : NotFound(result);
        }
    }
}
