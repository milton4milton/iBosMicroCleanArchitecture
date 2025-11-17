using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using ApplicationService.Application.Services;

namespace ApplicationService.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NotificationController : ControllerBase
    {
        private readonly INotificationService _service;

        public NotificationController(INotificationService service)
        {
            _service = service;
        }

        [HttpGet("{jobId:guid}")]
        public async Task<IActionResult> GetByJob(Guid jobId)
        {
            var result = await _service.GetByJobIdAsync(jobId);
            if (result == null) return NotFound();

            return Ok(result);
        }
    }
}
