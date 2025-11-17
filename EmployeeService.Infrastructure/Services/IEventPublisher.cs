using System.Threading.Tasks;
using EmployeeService.Domain.Entities;

namespace EmployeeService.Infrastructure.Services
{
    // ইভেন্ট পাবলিশার ইন্টারফেস (ইনফ্রা ইমপ্লিমেন্ট করবে)
    public interface IEventPublisher
    {
        Task PublishUserRegisteredAsync(User user);
    }
}
