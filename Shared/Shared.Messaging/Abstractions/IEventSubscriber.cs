using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Shared.Messaging.Abstractions
{
    // Background Worker এ ব্যবহার হবে (ApplicationService এ)
    public interface IEventSubscriber
    {
        void RegisterEventHandlers();
    }
}
