using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Quantum.API.Models.Request;
using Quantum.API.Models.Response;
using Quantum.API.Service;
using Quantum.API.Service.I;

namespace Quantum.API.Controllers
{
    //[Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ActivityController : ControllerBase
    {
        private readonly IActivityService _activityService;
        public ActivityController(IActivityService activityService)
        {
            _activityService=activityService;
        }
        [HttpGet("GetAllActivity")]
        public async Task<ActionResult<IEnumerable<ActivityResponce>>> GetAllActivity()
        {
            var users = await _activityService.GetAllActivity();
            return Ok(users);
        }

        [HttpGet("GetActivityById/{id}")]
        public async Task<ActionResult<ActivityResponce>> GetActivityById(int id)
        {
            var user = await _activityService.GetActivityById(id);
            if (user == null)
            {
                return NotFound();
            }

            return Ok(user);
        }

        [HttpPost("AddEditActivity")]
        public async Task<IActionResult> AddEditActivity([FromBody] ActivityRequest user)
        {
            await _activityService.AddEditActivity(user);
            return Ok();
        }

        [HttpDelete("DeleteActivity/{id}")]
        public async Task<IActionResult> DeleteActivity(int id)
        {
            await _activityService.DeleteActivity(id);
            return NoContent();
        }
    }
}
