using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Shared.Messaging.Abstractions
{
    // Event Publish এবং Subscribe করার মূল ইন্টারফেস
    public interface IEventBus
    {
        Task PublishAsync<T>(T @event) where T : class;      // ইভেন্ট পাঠানো
        void Subscribe<T, TH>()                              // সাবস্ক্রাইব করা
            where T : class
            where TH : IIntegrationEventHandler<T>;
    }
}
