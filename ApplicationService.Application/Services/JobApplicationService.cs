using System;
using System.Threading.Tasks;
using ApplicationService.Application.DTOs;
using ApplicationService.Domain.Entities;
using ApplicationService.Domain.Interfaces;
using ApplicationService.Infrastructure.Services;

namespace ApplicationService.Application.Services
{
    public class JobApplicationService : IJobApplicationService
    {
        private readonly IJobApplicationRepository _repo;
        private readonly IUnitOfWork _uow;
        private readonly IApplicationEventPublisher _publisher;

        public JobApplicationService(IJobApplicationRepository repo, IUnitOfWork uow, IApplicationEventPublisher publisher)
        {
            _repo = repo;
            _uow = uow;
            _publisher = publisher;
        }

        public async Task<JobApplicationDto> ApplyAsync(Guid jobId, Guid employeeId, string? coverLetter)
        {
            var existing = await _repo.GetByJobAndEmployeeAsync(jobId, employeeId);
            if (existing != null) throw new InvalidOperationException("আপনি ইতিমধ্যেই এই জবে apply করেছেন।");

            var entity = new JobApplication
            {
                JobId = jobId,
                EmployeeId = employeeId,
                CoverLetter = coverLetter
            };

            await _repo.AddAsync(entity);
            await _uow.SaveChangesAsync();

            // Publish event so other services can react
            await _publisher.PublishJobApplicationSubmittedAsync(entity);

            return new JobApplicationDto
            {
                Id = entity.Id,
                JobId = entity.JobId,
                EmployeeId = entity.EmployeeId,
                AppliedAt = entity.AppliedAt,
                CoverLetter = entity.CoverLetter
            };
        }

        public async Task<JobApplicationDto?> GetApplicationAsync(Guid jobId, Guid employeeId)
        {
            var entity = await _repo.GetByJobAndEmployeeAsync(jobId, employeeId);
            if (entity == null) return null;
            return new JobApplicationDto
            {
                Id = entity.Id,
                JobId = entity.JobId,
                EmployeeId = entity.EmployeeId,
                AppliedAt = entity.AppliedAt,
                CoverLetter = entity.CoverLetter
            };
        }
    }
}
