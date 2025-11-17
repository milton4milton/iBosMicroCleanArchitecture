using System;
using System.Threading.Tasks;
using ApplicationService.Application.DTOs;

namespace ApplicationService.Application.Services
{
    public interface INotificationService
    {
        Task<NotificationDto?> GetByJobIdAsync(Guid jobId);
    }
}
