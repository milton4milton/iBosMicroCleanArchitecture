using Microsoft.EntityFrameworkCore;
using ApplicationService.Domain.Entities;

namespace ApplicationService.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<JobNotification> JobNotifications { get; set; } = null!;
        public DbSet<JobApplication> JobApplications { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<JobApplication>(b =>
            {
                b.HasKey(x => x.Id);
                b.Property(x => x.CoverLetter).HasMaxLength(4000);
                b.HasIndex(x => new { x.JobId, x.EmployeeId }).IsUnique(); // prevent duplicate apply
            });
        }
    }
}
