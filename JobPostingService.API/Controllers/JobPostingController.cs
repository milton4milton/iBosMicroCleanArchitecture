using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using JobPostingService.Application.Services;
using JobPostingService.Application.DTOs;

namespace JobPostingService.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class JobPostingController : ControllerBase
    {
        private readonly IJobService _jobService;
        public JobPostingController(IJobService jobService)
        {
            _jobService = jobService;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateJobDto dto)
        {
            try
            {
                var created = await _jobService.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var job = await _jobService.GetByIdAsync(id);
            if (job == null) return NotFound();
            return Ok(job);
        }
    }
}
