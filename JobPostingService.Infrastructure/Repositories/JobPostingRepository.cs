using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using JobPostingService.Domain.Entities;
using JobPostingService.Domain.Interfaces;
using JobPostingService.Infrastructure.Data;

namespace JobPostingService.Infrastructure.Repositories
{
    // EF implementation of IJobPostingRepository
    public class JobPostingRepository : IJobPostingRepository
    {
        private readonly AppDbContext _db;
        public JobPostingRepository(AppDbContext db) { _db = db; }

        public IQueryable<JobPosting> Query() => _db.JobPostings.AsQueryable();

        public async Task<JobPosting?> GetByIdAsync(Guid id) =>
            await _db.JobPostings.FirstOrDefaultAsync(x => x.Id == id);

        public async Task AddAsync(JobPosting job) => await _db.JobPostings.AddAsync(job);

        public void Update(JobPosting job) => _db.JobPostings.Update(job);

        public void Remove(JobPosting job) => _db.JobPostings.Remove(job);
    }
}
