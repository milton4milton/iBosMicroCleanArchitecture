using System.Threading;
using System.Threading.Tasks;

namespace ApplicationService.Domain.Interfaces
{
    public interface IUnitOfWork
    {
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
