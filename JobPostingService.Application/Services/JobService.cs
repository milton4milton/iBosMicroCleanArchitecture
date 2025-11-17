using System;
using System.Threading.Tasks;
using JobPostingService.Domain.Interfaces;
using JobPostingService.Application.DTOs;
using JobPostingService.Domain.Entities;
using JobPostingService.Infrastructure.Services; // IEventPublisher

namespace JobPostingService.Application.Services
{
    // JobService implements create & get logic, plus event publish
    public class JobService : IJobService
    {
        private readonly IJobPostingRepository _repo;
        private readonly IUnitOfWork _uow;
        private readonly IEventPublisher _eventPublisher;

        public JobService(IJobPostingRepository repo, IUnitOfWork uow, IEventPublisher eventPublisher)
        {
            _repo = repo;
            _uow = uow;
            _eventPublisher = eventPublisher;
        }

        public async Task<JobDto> CreateAsync(CreateJobDto dto)
        {
            var job = new JobPosting
            {
                Id = Guid.NewGuid(),
                Title = dto.Title,
                Description = dto.Description,
                Location = dto.Location,
                PostedByUserId = dto.PostedByUserId,
                PostedAt = DateTime.UtcNow,
                IsActive = true
            };

            await _repo.AddAsync(job);
            await _uow.SaveChangesAsync();

            // Publish JobPostedEvent to message bus
            await _eventPublisher.PublishJobPostedAsync(job);

            return new JobDto
            {
                Id = job.Id,
                Title = job.Title,
                Description = job.Description,
                Location = job.Location,
                PostedByUserId = job.PostedByUserId,
                PostedAt = job.PostedAt,
                IsActive = job.IsActive
            };
        }

        public async Task<JobDto?> GetByIdAsync(Guid id)
        {
            var job = await _repo.GetByIdAsync(id);
            if (job == null) return null;
            return new JobDto
            {
                Id = job.Id,
                Title = job.Title,
                Description = job.Description,
                Location = job.Location,
                PostedByUserId = job.PostedByUserId,
                PostedAt = job.PostedAt,
                IsActive = job.IsActive
            };
        }
    }
}
