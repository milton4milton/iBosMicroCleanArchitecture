using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Events
{
    public class UserRegisteredEvent
    {
        public Guid UserId { get; set; }
        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";
        public DateTime RegisteredAt { get; set; }

        public UserRegisteredEvent(Guid userId, string fullName, string email)
        {
            UserId = userId;
            FullName = fullName;
            Email = email;
            RegisteredAt = DateTime.UtcNow;
        }
    }

}
