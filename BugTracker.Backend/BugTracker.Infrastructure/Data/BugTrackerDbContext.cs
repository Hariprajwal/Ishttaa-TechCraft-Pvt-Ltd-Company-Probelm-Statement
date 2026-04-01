using BugTracker.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace BugTracker.Infrastructure.Data
{
    public class BugTrackerDbContext : DbContext
    {
        public BugTrackerDbContext(DbContextOptions<BugTrackerDbContext> options) : base(options)
        {
        }

        public DbSet<Bug> Bugs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Bug entity properties (optional, EF handles most by conventions)
            modelBuilder.Entity<Bug>()
                .Property(b => b.Title)
                .IsRequired()
                .HasMaxLength(200);

            modelBuilder.Entity<Bug>()
                .Property(b => b.Description)
                .IsRequired()
                .HasMaxLength(1000);
        }
    }
}
