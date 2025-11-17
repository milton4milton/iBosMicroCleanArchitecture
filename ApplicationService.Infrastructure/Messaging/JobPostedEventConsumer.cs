using MassTransit;
using System.Threading.Tasks;
using Shared.Events;       // আপনার Shared.Events থেকে
using ApplicationService.Domain.Entities;
using ApplicationService.Domain.Interfaces;

namespace ApplicationService.Infrastructure.Messaging
{
    // যখন JobPostedEvent আসবে, তখন এই consumer কাজ করবে।
    public class JobPostedEventConsumer : IConsumer<JobPostedEvent>
    {
        private readonly IJobNotificationRepository _repo;
        private readonly IUnitOfWork _uow;

        public JobPostedEventConsumer(IJobNotificationRepository repo, IUnitOfWork uow)
        {
            _repo = repo;
            _uow = uow;
        }

        public async Task Consume(ConsumeContext<JobPostedEvent> context)
        {
            var evt = context.Message;

            var notification = new JobNotification
            {
                JobId = evt.JobId,
                Title = evt.Title,
               // PostedByUserId = evt.PostedByUserId,
                PostedAt = evt.PostedAt
            };

            await _repo.AddAsync(notification);
            await _uow.SaveChangesAsync();
        }
    }
}
