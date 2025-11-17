using System;

namespace JobPostingService.Application.DTOs
{
    // API থেকে গ্রাহিত ডেটা: জব তৈরি করার জন্য DTO
    public class CreateJobDto
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public Guid PostedByUserId { get; set; }
    }
}
