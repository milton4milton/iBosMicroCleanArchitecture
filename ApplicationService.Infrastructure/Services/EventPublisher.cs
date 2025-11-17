using MassTransit;
using ApplicationService.Domain.Entities;
using Shared.Events.Events;

namespace ApplicationService.Infrastructure.Services
{
    // ApplicationService থেকে অন্যান্য সার্ভিসকে জানাতে Event publish করার ক্লাস
    public class EventPublisher : IApplicationEventPublisher
    {
        private readonly IBus _bus;
        public EventPublisher(IBus bus) { _bus = bus; }

        public async Task PublishJobApplicationSubmittedAsync(JobApplication entity)
        {
            var evt = new JobApplicationSubmittedEvent(
                entity.Id,
                entity.JobId,
                entity.EmployeeId,
                entity.AppliedAt,
                entity.CoverLetter
            );

            await _bus.Publish(evt);
        }
    }

    // Interface in Infrastructure or Application boundary
    public interface IApplicationEventPublisher
    {
        Task PublishJobApplicationSubmittedAsync(JobApplication entity);
    }
}
