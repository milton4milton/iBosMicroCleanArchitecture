using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using ApplicationService.Application.Services;

namespace ApplicationService.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class JobApplicationController : ControllerBase
    {
        private readonly IJobApplicationService _service;
        public JobApplicationController(IJobApplicationService service) { _service = service; }

        // Protected endpoint: Authorization header with Bearer token required
        [HttpPost("apply")]
        [Authorize]
        public async Task<IActionResult> Apply([FromBody] ApplyRequestDto dto)
        {
            // Token থেকে employee id বের করা — JWT-এ sub বা NameIdentifier কন্টেইন করে আছে
            var sub = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                   ?? User.FindFirst(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub)?.Value;

            if (string.IsNullOrWhiteSpace(sub) || !Guid.TryParse(sub, out var employeeId))
                return Unauthorized(new { error = "Invalid token: employee id missing." });

            try
            {
                var result = await _service.ApplyAsync(dto.JobId, employeeId, dto.CoverLetter);
                return Ok(result);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("me/{jobId:guid}")]
        [Authorize]
        public async Task<IActionResult> MyApplication(Guid jobId)
        {
            var sub = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                   ?? User.FindFirst(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub)?.Value;

            if (string.IsNullOrWhiteSpace(sub) || !Guid.TryParse(sub, out var employeeId))
                return Unauthorized();

            var result = await _service.GetApplicationAsync(jobId, employeeId);
            if (result == null) return NotFound();
            return Ok(result);
        }
    }

    public class ApplyRequestDto
    {
        public Guid JobId { get; set; }
        public string? CoverLetter { get; set; }
    }
}
