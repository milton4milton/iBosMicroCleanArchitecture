using System.Threading.Tasks;
using MassTransit;
using EmployeeService.Domain.Entities;
using Shared.Events;

namespace EmployeeService.Infrastructure.Services
{
    // MassTransit IBus ব্যবহার করে UserRegisteredEvent publish করে
    public class EventPublisher : IEventPublisher
    {
        private readonly IBus _bus;
        public EventPublisher(IBus bus) { _bus = bus; }

        public async Task PublishUserRegisteredAsync(User user)
        {
            var evt = new Shared.Events.UserRegisteredEvent(user.Id, user.Email, user.FullName);
            await _bus.Publish(evt);
        }
    }
}
