using System;

namespace ApplicationService.Application.DTOs
{
    public class JobApplicationDto
    {
        public Guid Id { get; set; }
        public Guid JobId { get; set; }
        public Guid EmployeeId { get; set; }
        public DateTime AppliedAt { get; set; }
        public string? CoverLetter { get; set; }
    }
}
