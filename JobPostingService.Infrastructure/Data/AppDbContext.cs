using Microsoft.EntityFrameworkCore;
using JobPostingService.Domain.Entities;

namespace JobPostingService.Infrastructure.Data
{
    // EF Core DbContext - এখানে DbSet সংজ্ঞা আছে
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<JobPosting> JobPostings { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<JobPosting>(b =>
            {
                b.HasKey(x => x.Id);
                b.Property(x => x.Title).IsRequired().HasMaxLength(250);
                b.Property(x => x.Description).IsRequired().HasMaxLength(4000);
                b.Property(x => x.Location).HasMaxLength(250);
                b.Property(x => x.PostedAt).IsRequired();
                b.Property(x => x.IsActive).IsRequired();
            });
        }
    }
}
