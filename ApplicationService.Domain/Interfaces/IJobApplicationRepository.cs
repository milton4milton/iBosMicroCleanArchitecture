using System;
using System.Linq;
using System.Threading.Tasks;
using ApplicationService.Domain.Entities;

namespace ApplicationService.Domain.Interfaces
{
    // JobApplication repository abstraction
    public interface IJobApplicationRepository
    {
        IQueryable<JobApplication> Query();
        Task AddAsync(JobApplication entity);
        Task<JobApplication?> GetByJobAndEmployeeAsync(Guid jobId, Guid employeeId);
    }
}
