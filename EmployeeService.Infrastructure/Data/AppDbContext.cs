using Microsoft.EntityFrameworkCore;
using EmployeeService.Domain.Entities;

namespace EmployeeService.Infrastructure.Data
{
    // EF Core DbContext (Infrastructure)
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>(b =>
            {
                b.HasKey(x => x.Id);
                b.HasIndex(x => x.Email).IsUnique();
                b.Property(x => x.FullName).IsRequired().HasMaxLength(250);
                b.Property(x => x.Email).IsRequired().HasMaxLength(200);
                b.Property(x => x.PasswordHash).IsRequired();
                b.Property(x => x.CreatedAt).HasDefaultValueSql("now()");
            });
        }
    }
}
