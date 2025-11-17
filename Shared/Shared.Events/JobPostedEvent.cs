using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Events
{
    public class JobPostedEvent
    {
        public Guid JobId { get; set; }
        public string Title { get; set; } = "";
        public string Department { get; set; } = "";
        public DateTime PostedAt { get; set; }

        public JobPostedEvent(Guid jobId, string title, string department)
        {
            JobId = jobId;
            Title = title;
            Department = department;
            PostedAt = DateTime.UtcNow;
        }
    }
}
