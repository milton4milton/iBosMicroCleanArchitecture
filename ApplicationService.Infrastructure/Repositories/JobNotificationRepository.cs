using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ApplicationService.Domain.Entities;
using ApplicationService.Domain.Interfaces;
using ApplicationService.Infrastructure.Data;

namespace ApplicationService.Infrastructure.Repositories
{
    public class JobNotificationRepository : IJobNotificationRepository
    {
        private readonly AppDbContext _db;

        public JobNotificationRepository(AppDbContext db)
        {
            _db = db;
        }

        public IQueryable<JobNotification> Query() => _db.JobNotifications.AsQueryable();

        public async Task AddAsync(JobNotification entity)
        {
            await _db.JobNotifications.AddAsync(entity);
        }

        public async Task<JobNotification?> GetByJobIdAsync(Guid jobId)
        {
            return await _db.JobNotifications.FirstOrDefaultAsync(x => x.JobId == jobId);
        }
    }
}
