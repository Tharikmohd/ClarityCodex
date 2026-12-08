using Claritycodex.DTOs.LeaveRequest;
using Claritycodex.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Claritycodex.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    
    public class LeaveRequestController : ControllerBase
    {
        ILeaveRequestService leaverequest;
        public LeaveRequestController(ILeaveRequestService leaveservice)
        {
            leaverequest = leaveservice;
        }

        [HttpPost("create")]
        [Authorize (Roles = "Parent")]

        public async Task<IActionResult> CreateLeaveRequest(LeaveRequestCreateDto dto)
        {
            var userid = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var result = await leaverequest.CreateLeaveRequestAsync(userid, dto);

            if (!result.success)
                return Conflict(result);

            return Ok(result);
        }

        [HttpGet("my-children")]
        [Authorize(Roles = "Parent")]
        public async Task<IActionResult> GetLeaveRequest()
        {
            var userid = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var result = await leaverequest.GetMyLeaveRequestsAsync(userid);

            return Ok(result);
        }

        [HttpGet("all")]
        [Authorize (Roles = "admin, staff")]
        public async Task<IActionResult> GetAllLeaveRequest()
        {
            var result = await leaverequest.GetAllLeaveRequestsAsync();

            return Ok(result);

        }

        [HttpPut("review/{id}")]
        [Authorize(Roles = "admin, staff")]

        public async Task<IActionResult> ReviewLeave(int id, LeaveRequestReviewDto dto)
        {
            var result = await leaverequest.ReviewLeaveRequestAsync(id, dto);
            if (!result.success)
                return Conflict(result);

            return Ok(result);

        }

        [HttpPut("my-children/leave/{id}")]
        [Authorize(Roles = "Parent")]
        public async Task<IActionResult> CancelLeave(int id)
        {
            var userid = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var result = await leaverequest.CancelLeaveRequestAsync(userid, id);
            if (!result.success)
                return Conflict(result);

            return Ok(result);

        }


    }
}
