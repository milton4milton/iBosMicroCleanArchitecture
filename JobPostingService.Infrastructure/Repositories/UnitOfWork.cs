using System.Threading;
using System.Threading.Tasks;
using JobPostingService.Domain.Interfaces;
using JobPostingService.Infrastructure.Data;

namespace JobPostingService.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _db;
        public UnitOfWork(AppDbContext db) { _db = db; }

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
            await _db.SaveChangesAsync(cancellationToken);
    }
}
