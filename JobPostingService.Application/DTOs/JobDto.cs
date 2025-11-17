using System;

namespace JobPostingService.Application.DTOs
{
    // API তে রিটার্ন করার জন্য সিম্পল DTO
    public class JobDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public Guid PostedByUserId { get; set; }
        public DateTime PostedAt { get; set; }
        public bool IsActive { get; set; }
    }
}
