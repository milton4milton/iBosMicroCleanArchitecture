using System;
using System.Threading.Tasks;
using ApplicationService.Application.DTOs;

namespace ApplicationService.Application.Services
{
    public interface IJobApplicationService
    {
        Task<JobApplicationDto> ApplyAsync(Guid jobId, Guid employeeId, string? coverLetter);
        Task<JobApplicationDto?> GetApplicationAsync(Guid jobId, Guid employeeId);
    }
}
