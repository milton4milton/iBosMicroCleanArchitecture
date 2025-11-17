using System;
using System.Threading.Tasks;
using JobPostingService.Application.DTOs;

namespace JobPostingService.Application.Services
{
    // Application-layer service: usecases for JobPosting
    public interface IJobService
    {
        Task<JobDto> CreateAsync(CreateJobDto dto);
        Task<JobDto?> GetByIdAsync(Guid id);
    }
}
