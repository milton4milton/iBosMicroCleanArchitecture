using System.Threading.Tasks;
using MassTransit;
using JobPostingService.Domain.Entities;
using Shared.Events; // <-- Shared.Events প্রজেক্টে JobPostedEvent ক্লাস

namespace JobPostingService.Infrastructure.Services
{
    // MassTransit IBus ব্যবহার করে ইভেন্ট পাবলিশ করে
    public class EventPublisher : IEventPublisher
    {
        private readonly IBus _bus;
        public EventPublisher(IBus bus) { _bus = bus; }

        public async Task PublishJobPostedAsync(JobPosting job)
        {
            var evt = new JobPostedEvent(
                job.Id,
                job.Title,
                job.Description
                //,
                //job.PostedByUserId,
                //job.PostedAt
            );

            await _bus.Publish(evt);
        }
    }
}
