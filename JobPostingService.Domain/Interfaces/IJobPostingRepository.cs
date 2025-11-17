using System;
using System.Linq;
using System.Threading.Tasks;
using JobPostingService.Domain.Entities;

namespace JobPostingService.Domain.Interfaces
{
    // Repository abstraction for JobPosting
    public interface IJobPostingRepository
    {
        IQueryable<JobPosting> Query();
        Task<JobPosting?> GetByIdAsync(Guid id);
        Task AddAsync(JobPosting job);
        void Update(JobPosting job);
        void Remove(JobPosting job);
    }
}
