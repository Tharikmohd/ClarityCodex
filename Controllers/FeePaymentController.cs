using Claritycodex.DTOs.FeePayment;
using Claritycodex.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Claritycodex.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FeePaymentController : ControllerBase
    {
        private readonly IFeePaymentService fpservice;
        public FeePaymentController(IFeePaymentService fpayservice)
        {
            fpservice = fpayservice;
        }

        [HttpPost("create")]
        [Authorize(Roles = "admin, staff")]
        public async Task<IActionResult> CreatePayment(FeePaymentCreateDto dto)
        {
            var result = await fpservice.CreatePaymentAsync(dto);
            if (!result.success)
                return Conflict(result);

            return Ok(result);
        }

        [HttpGet("all")]
        [Authorize(Roles = "admin, staff")]
        public async Task<IActionResult> GetAllPayment()
        {
            var result = await fpservice.GetAllPaymentsAsync();
            if (result.Count == 0)
                return NotFound(new { message = "Fees Payment record not found" });

            return Ok(result);
        }

        [HttpGet("{id:int}")]
        [Authorize(Roles = "admin, staff")]
        public async Task<IActionResult> GetPaymentById(int id)
        {
            var result = await fpservice.GetPaymentByIdAsync(id);
            if (result == null)
                return NotFound(new { message = "Fees Payment record not found" });

            return Ok(result);
        }

        [HttpGet("student/{studentcode}")]
        [Authorize(Roles = "admin, staff")]
        public async Task<IActionResult> GetPaymentByStudentcode(string studentcode)
        {
            var result = await fpservice.GetPaymentsByStudentCodeAsync(studentcode);

            if (result.Count == 0)
                return NotFound(new { message = "No payment records found for this student" });

            return Ok(result);
        }

        [HttpGet("balances")]
        [Authorize(Roles = "admin, staff")]
        public async Task<IActionResult> GetFeeBalances()
        {
            var result = await fpservice.GetFeeBalancesAsync();

            return Ok(result);
        }

        [HttpGet("fee/{feeid:int}")]
        [Authorize(Roles = "admin, staff")]
        public async Task<IActionResult> GetPaymentsByFeeId(int feeid)
        {
            var result = await fpservice.GetPaymentsByFeeIdAsync(feeid);

            if (result.Count == 0)
                return NotFound(new { message = "No payment records found for this fee" });

            return Ok(result);
        }

        [HttpGet("parent/my-payments")]
        [Authorize(Roles = "Parent")]
        public async Task<IActionResult> GetPaymentByParent()
        {
            var useridClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(useridClaim, out var userid))
                return Unauthorized();

            var result = await fpservice.GetPaymentsByParentIdAsync(userid);

            if (result.Count == 0)
                return NotFound(new
                {
                    message = "No payment records found"
                });

            return Ok(result);
        }

        [HttpPut("update/{id:int}")]
        [Authorize(Roles = "admin, staff")]
        public async Task<IActionResult> UpdatePayment(int id, FeePaymentUpdateDto dto)
        {
            var result = await fpservice.UpdatePaymentAsync(id, dto);

            if (!result.success)
                return Conflict(result);

            return Ok(result);
        }

        [HttpPut("cancel/{id:int}")]
        [Authorize(Roles = "admin, staff")]
        public async Task<IActionResult> CancelPayment(int id, FeePaymentCancelDto dto)
        {
            var result = await fpservice.CancelPaymentAsync(id, dto);

            if (!result.success)
                return Conflict(result);

            return Ok(result);
        }
    }
}
