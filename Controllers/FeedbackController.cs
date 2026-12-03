using Claritycodex.DTOs.Feedback;
using Claritycodex.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Claritycodex.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FeedbackController : ControllerBase
    {
        private readonly IFeedbackService feedservice;
        public FeedbackController(IFeedbackService service)
        {
            feedservice = service;
        }

        [HttpPost("create")]
        [Authorize(Roles = "Parent")]
        public async Task <IActionResult> CreateFeedback(FeedbackCreateDto dto)
        {
            var userid = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var result = await feedservice.CreateFeedbackAsync(userid, dto);
            if (!result.success)
                return Conflict(result);

            return Ok(result);
        }

        [HttpGet("all")]
        [Authorize(Roles ="admin,staff")]
        public async Task <IActionResult> GetAllFeedback()
        {
            var result = await feedservice.GetAllFeedbackAsync();
            if (result == null)
                return NotFound(new { message = "Feedback not found" });


            return Ok(result);
            
        }

        [HttpGet("{id:int}")]
        [Authorize (Roles ="admin,staff")]
        public async Task <IActionResult> GetByIdFeeback(int id)
        {
            var result = await feedservice.GetFeedbackByIdAsync(id);
            if (result == null)
                return NotFound(new { message = "Feedback not found" });


            return Ok(result);

        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = "Parent")]
        public async Task <IActionResult> UpdateFeedback(int id, FeedbackEditDto dto)
        {
            var userid = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var result = await feedservice.EditFeedbackAsync(userid, id, dto);
            if (!result.success)
                return Conflict(result);

            return Ok(result);
        }

        [HttpPut("feed/{id:int}")]
        [Authorize(Roles ="admin,staff")]
        public async Task <IActionResult> UpdateFeedback(int id, FeedbackUpdateDto dto)
        {
            var result = await feedservice.UpdateFeedbackAsync(id, dto);
            if (!result.success)
                return Conflict(result);

            return Ok(result);
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles ="Parent")]
        public async Task <IActionResult> DeleteFeedback( int id)
        {
            var userid = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var result = await feedservice.DeleteMyFeedbackAsync(userid, id);
            if (!result.success)
                return Conflict(result);

            return Ok(result);

        }
        [HttpGet("my/{id:int}")]
        [Authorize(Roles = "Parent")]
        public async Task<IActionResult> GetMyFeedbackById(int id)
        {
            var userid = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var result = await feedservice.GetMyFeedbackByIdAsync(userid, id);

            if (result == null)
                return NotFound(new { message = "Feedback not found" });

            return Ok(result);
        }

        [HttpGet("my-feedback")]
        [Authorize(Roles = "Parent")]
        public async Task<IActionResult> GetMyFeedback()
        {
            var userid = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var result = await feedservice.GetMyFeedbackAsync(userid);
            if (result == null)
                return NotFound(new { message = "Feedback not found" });


            return Ok(result);
        }
    }
}
