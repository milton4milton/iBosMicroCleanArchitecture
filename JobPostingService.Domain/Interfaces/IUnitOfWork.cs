using System.Threading;
using System.Threading.Tasks;

namespace JobPostingService.Domain.Interfaces
{
    // UnitOfWork abstraction for committing changes
    public interface IUnitOfWork
    {
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
