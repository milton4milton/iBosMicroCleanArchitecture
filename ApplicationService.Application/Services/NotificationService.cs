using System;
using System.Linq;
using System.Threading.Tasks;
using ApplicationService.Application.DTOs;
using ApplicationService.Domain.Interfaces;

namespace ApplicationService.Application.Services
{
    public class NotificationService : INotificationService
    {
        private readonly IJobNotificationRepository _repo;

        public NotificationService(IJobNotificationRepository repo)
        {
            _repo = repo;
        }

        public async Task<NotificationDto?> GetByJobIdAsync(Guid jobId)
        {
            var data = await _repo.GetByJobIdAsync(jobId);
            if (data == null) return null;

            return new NotificationDto
            {
                Id = data.Id,
                JobId = data.JobId,
                Title = data.Title,
                PostedByUserId = data.PostedByUserId,
                PostedAt = data.PostedAt
            };
        }
    }
}
