using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Shared.Messaging.Abstractions
{
    // সকল ইন্টিগ্রেশন ইভেন্টের Base Model
    public abstract class IntegrationEvent
    {
        public Guid EventId { get; private set; } = Guid.NewGuid();
        public DateTime OccurredAt { get; private set; } = DateTime.UtcNow;
    }
}
