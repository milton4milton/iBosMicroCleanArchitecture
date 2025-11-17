using System.Linq;
using System.Threading.Tasks;
using ApplicationService.Domain.Entities;

namespace ApplicationService.Domain.Interfaces
{
    public interface IJobNotificationRepository
    {
        IQueryable<JobNotification> Query();
        Task AddAsync(JobNotification entity);
        Task<JobNotification?> GetByJobIdAsync(Guid jobId);
    }
}
