using System.Threading.Tasks;
using JobPostingService.Domain.Entities;

namespace JobPostingService.Infrastructure.Services
{
    // Application layer থেকে Infra layer এ ডিপেন্ডেন্সি ইনজেকশনের জন্য interface
    public interface IEventPublisher
    {
        Task PublishJobPostedAsync(JobPosting job);
    }
}
