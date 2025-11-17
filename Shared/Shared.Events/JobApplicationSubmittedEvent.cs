using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Events.Events
{
    // ApplicationService যখন কেউ জব-এ apply করবে তখন এই ইভেন্ট পাবলিশ করবে
    public class JobApplicationSubmittedEvent
    {
        public Guid ApplicationId { get; set; }
        public Guid JobId { get; set; }
        public Guid EmployeeId { get; set; }
        public DateTime AppliedAt { get; set; }
        public string? CoverLetter { get; set; }

        // parameterless serializer-friendly ctor
        public JobApplicationSubmittedEvent() { }

        public JobApplicationSubmittedEvent(Guid applicationId, Guid jobId, Guid employeeId, DateTime appliedAt, string? coverLetter)
        {
            ApplicationId = applicationId;
            JobId = jobId;
            EmployeeId = employeeId;
            AppliedAt = appliedAt;
            CoverLetter = coverLetter;
        }
    }
}
