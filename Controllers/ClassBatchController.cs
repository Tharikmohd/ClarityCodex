
using Claritycodex.DTOs.ClassBatch;
using Claritycodex.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Claritycodex.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "admin")]
    public class ClassBatchController : ControllerBase
    {
        private readonly IClassBatchService batchservice;

        public ClassBatchController(IClassBatchService service)
        {
            batchservice = service;
        }

        // CREATE BATCH
        [HttpPost("create")]
        public async Task<IActionResult> CreateBatch(ClassBatchCreateDto dto)
        {
            var result = await batchservice.CreateBatchAsync(dto);

            return result.success
                ? Ok(result)
                : BadRequest(result);
        }

        // GET ALL BATCHES
        [HttpGet("all")]
        public async Task<IActionResult> GetAllBatches()
        {
            var result = await batchservice.GetAllBatchesAsync();

            return Ok(result);
        }

        // GET BATCH BY CODE
        [HttpGet("{batchcode}")]
        public async Task<IActionResult> GetBatchByCode(string batchcode)
        {
            var result = await batchservice.GetBatchByCodeAsync(batchcode);

            return result.success
                ? Ok(result)
                : NotFound(result);
        }

        // UPDATE BATCH
        [HttpPut("update/{batchcode}")]
        public async Task<IActionResult> UpdateBatch(
            string batchcode, ClassBatchUpdateDto dto)
        {
            var result = await batchservice.UpdateBatchAsync(batchcode, dto);

            return result.success
                ? Ok(result)
                : result.message == "Batch not found"
                    ? NotFound(result)
                    : BadRequest(result);
        }

        // UPDATE BATCH STATUS
        [HttpPatch("status/{batchcode}")]
        public async Task<IActionResult> UpdateBatchStatus(
            string batchcode, ClassBatchStatusUpdateDto dto)
        {
            var result = await batchservice.UpdateBatchStatusAsync(batchcode, dto);

            return result.success
                ? Ok(result)
                : NotFound(result);
        }

        // DELETE BATCH (SOFT DELETE)
        [HttpDelete("delete/{batchcode}")]
        public async Task<IActionResult> DeleteBatch(string batchcode)
        {
            var result = await batchservice.DeleteBatchAsync(batchcode);

            return result.success
                ? Ok(result)
                : NotFound(result);
        }
    }
}
