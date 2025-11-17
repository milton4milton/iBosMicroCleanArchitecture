using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Shared.Messaging.Abstractions
{
    // প্রতিটি সার্ভিস নিজ নিজ ভাবে ইভেন্ট handle করবে
    public interface IIntegrationEventHandler<T>
    {
        Task Handle(T @event);
    }
}
