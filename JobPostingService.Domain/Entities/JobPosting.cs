using System;

namespace JobPostingService.Domain.Entities
{
    // Domain Entity: JobPosting
    // চাকরি সম্পর্কিত মূখ্য তথ্য এখানে থাকবে
    public class JobPosting
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public Guid PostedByUserId { get; set; }    // যিনি পোস্ট করেছেন তার ইউজার আইডি
        public DateTime PostedAt { get; set; } = DateTime.UtcNow;
        public bool IsActive { get; set; } = true;
    }
}
