using System;

namespace ApplicationService.Domain.Entities
{
    // যখন JobPostingService নতুন জব পোস্ট করবে,
    // ApplicationService সেই ইভেন্ট সংরক্ষণ করবে।
    public class JobNotification
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid JobId { get; set; }
        public string Title { get; set; } = string.Empty;
        public Guid PostedByUserId { get; set; }
        public DateTime PostedAt { get; set; }
        public bool IsProcessed { get; set; } = false;
    }
}
