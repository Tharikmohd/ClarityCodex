
using Claritycodex.DTOs.Announcement;
using Claritycodex.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Claritycodex.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AnnouncementController : ControllerBase
    {
        private readonly IAnnouncementService announcementService;

        public AnnouncementController(IAnnouncementService service)
        {
            announcementService = service;
        }

        // Create Announcement
        [HttpPost("create")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> CreateAnnouncement(
            AnnouncementCreateDto dto)
        {
            var userid = int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var result = await announcementService
                .CreateAnnouncementAsync(userid, dto);

            if (!result.success)
                return Conflict(result);

            return Ok(result);
        }

        // Get All Announcements
        [HttpGet("all")]
        [Authorize(Roles = "admin,staff,Parent")]
        public async Task<IActionResult> GetAllAnnouncements()
        {
            var result = await announcementService
                .GetAllAnnouncementsAsync();

            return Ok(result);
        }

        // Get Announcement By ID
        [HttpGet("{id:int}")]
        [Authorize(Roles = "admin,staff,Parent")]
        public async Task<IActionResult> GetAnnouncementById(int id)
        {
            var result = await announcementService
                .GetAnnouncementByIdAsync(id);

            if (result == null)
                return NotFound(new
                {
                    message = "Announcement not found"
                });

            return Ok(result);
        }

        // Update Announcement
        [HttpPut("{id:int}")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> UpdateAnnouncement(int id,AnnouncementUpdateDto dto)
        {
            var result = await announcementService
                .UpdateAnnouncementAsync(id, dto);

            if (!result.success)
                return Conflict(result);

            return Ok(result);
        }

        // Delete Announcement
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> DeleteAnnouncement(int id)
        {
            var result = await announcementService
                .DeleteAnnouncementAsync(id);

            if (!result.success)
                return Conflict(result);

            return Ok(result);
        }
    }
}
