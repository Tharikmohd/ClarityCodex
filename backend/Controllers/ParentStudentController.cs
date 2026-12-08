using Claritycodex.DTOs.ParentStudent;
using Claritycodex.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Claritycodex.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize (Roles = "admin, staff")]
    public class ParentStudentController : ControllerBase
    {
        private readonly IParentStudentService pstdservice;
        public ParentStudentController(IParentStudentService service)
        {
            pstdservice = service;
            
        }

        [HttpPost("create")]
        public async Task<IActionResult> LinkParentStudent(ParentStudentCreateDto dto)
        {
            var result = await pstdservice.LinkParentStudentAsync(dto);
            if (!result.success)
                return Conflict(result);

            return Ok(result);
        }

        [HttpGet("parent/{parentcode}")]
        public async Task<IActionResult> GetParentStudent(string parentcode)
        {
            var result = await pstdservice.GetStudentsByParentCodeAsync(parentcode);

            if (!result.success)
                return NotFound(result); ;

            return Ok(result);
        }

        [HttpGet("student/{studentcode}")]
        public async Task<IActionResult> GetStudentParent(string studentcode)
        {
            var result = await pstdservice.GetParentByStudentCodeAsync(studentcode);
            if (!result.success)
                return Conflict(result);

            return Ok(result);
        }

        [HttpDelete("unlink/{parentcode}/{studentcode}")]
        public async Task<IActionResult> UnlinkParent(string parentcode, string studentcode)
        {
            var result = await pstdservice.DeleteLinkStudentParent(parentcode, studentcode);
            if (!result.success)
                return Conflict(result);

            return Ok(result);
        }
    }
}
