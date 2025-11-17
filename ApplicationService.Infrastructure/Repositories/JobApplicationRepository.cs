using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ApplicationService.Domain.Entities;
using ApplicationService.Domain.Interfaces;
using ApplicationService.Infrastructure.Data;

namespace ApplicationService.Infrastructure.Repositories
{
    public class JobApplicationRepository : IJobApplicationRepository
    {

        private readonly AppDbContext _db;
        public JobApplicationRepository(AppDbContext db) { _db = db; }

        public IQueryable<JobApplication> Query() => _db.JobApplications.AsQueryable();

        public async Task AddAsync(JobApplication entity) => await _db.JobApplications.AddAsync(entity);

        public async Task<JobApplication?> GetByJobAndEmployeeAsync(Guid jobId, Guid employeeId) =>
            await _db.JobApplications.FirstOrDefaultAsync(x => x.JobId == jobId && x.EmployeeId == employeeId);




        //private readonly AppDbContext _db;

        //public JobApplicationRepository(AppDbContext db)
        //{
        //    _db = db;
        //}

        //public IQueryable<JobApplication> Query() => _db.Set<JobApplication>().AsQueryable();

        //public async Task AddAsync(JobApplication entity)
        //{
        //    await _db.Set<JobApplication>().AddAsync(entity);
        //}

        //public async Task<JobApplication?> GetByJobAndEmployeeAsync(Guid jobId, Guid employeeId)
        //{
        //    return await _db.Set<JobApplication>()
        //        .FirstOrDefaultAsync(x => x.JobId == jobId && x.EmployeeId == employeeId);
        //}
    }
}
