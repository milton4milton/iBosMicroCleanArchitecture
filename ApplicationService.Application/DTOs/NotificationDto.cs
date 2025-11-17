using System;

namespace ApplicationService.Application.DTOs
{
    // API তে রিটার্ন করার জন্য সিম্পল DTO
    public class NotificationDto
    {
        public Guid Id { get; set; }
        public Guid JobId { get; set; }
        public string Title { get; set; } = string.Empty;
        public Guid PostedByUserId { get; set; }
        public DateTime PostedAt { get; set; }
    }
}
