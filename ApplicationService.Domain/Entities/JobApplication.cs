using System;

namespace ApplicationService.Domain.Entities
{
    // Employee user কোন job apply করেছে তা সংরক্ষণের জন্য entity
    public class JobApplication
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid JobId { get; set; }          // কোন job
        public Guid EmployeeId { get; set; }     // EmployeeService থেকে user id
        public DateTime AppliedAt { get; set; } = DateTime.UtcNow;
        public string? CoverLetter { get; set; } // Optional
    }
}
