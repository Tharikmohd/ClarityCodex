
using Claritycodex.DTOs.Chatbot;
using Claritycodex.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Claritycodex.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Parent")]
    public class ChatbotController : ControllerBase
    {
        private readonly IChatbotService chatbotService;

        public ChatbotController(IChatbotService service)
        {
            chatbotService = service;
        }

        [HttpPost("message")]
        public async Task<IActionResult> SendMessage(ChatRequestDto dto)
        {
            var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(userIdValue, out int userId))
            {
                return Unauthorized(new
                {
                    message = "Invalid user authentication."
                });
            }

            var result = await chatbotService.GetResponseAsync(userId,dto.Message, dto.StudentId);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }
    }
}
