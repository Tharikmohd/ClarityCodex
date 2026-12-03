using Claritycodex.DTOs.Parent;
using Claritycodex.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Claritycodex.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "admin, staff")]
    public class ParentController : ControllerBase
    {
        private readonly IParentService service;

        public ParentController(IParentService parentservice)
        {
            service = parentservice;
        }

        [HttpPost("register")]
        public async Task<IActionResult> ParentRegister(ParentRegistrationDto dto)
        {
            var result = await service.RegisterParentAsync(dto);
            if (!result.success)
                return Conflict(result);

            return Ok(result);
        }

        [HttpPut("{parentcode}")]
        public async Task <IActionResult> UpdateParent(string parentcode, ParentUpdateDto dto)
        {
            var result = await service.UpdateParentAsync(parentcode, dto);
            if (!result.success)
                return Conflict(result);

            return Ok(result);
                
        }

        [HttpPatch("{parentcode}/status")]
        public async Task<IActionResult> UpdateParentStatus(string parentcode,ParentStatusUpdateDto dto)
        {
            var result = await service.UpdateParentStatusAsync(parentcode, dto);
            if (!result.success)
                return Conflict(result);

            return Ok(result);

        }

        [HttpDelete("{parentcode}")]

        public async Task<IActionResult> DeleteParentAsync(string parentcode)
        {
            var result = await service.DeleteParentAsync(parentcode);
            if (!result.success)
                return Conflict(result);

            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetParentAsync()
        {
            var result = await service.GetParentAsync();

            if (!result.success)
                return NotFound(result);

            return Ok(result);
        }


    }
}
