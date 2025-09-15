using Microsoft.EntityFrameworkCore;
using EntropiaMiningTracker.Database.Entities;
using System.Runtime.Versioning;

namespace EntropiaMiningTracker.Database.Data
{
    [SupportedOSPlatform("windows")]
    public class MiningTrackerDbContext : DbContext
    {
        public DbSet<MiningSessionEntity> MiningSessions { get; set; }
        public DbSet<ClaimEntity> Claims { get; set; }
        public DbSet<DropLocationEntity> DropLocations { get; set; }
        public DbSet<MiningToolEntity> MiningTools { get; set; }

        public MiningTrackerDbContext(DbContextOptions<MiningTrackerDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<MiningSessionEntity>()
                .HasMany(m => m.Claims)
                .WithOne(c => c.MiningSession)
                .HasForeignKey(c => c.MiningSessionId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<MiningSessionEntity>()
                .HasMany(m => m.DropLocations)
                .WithOne(d => d.MiningSession)
                .HasForeignKey(d => d.MiningSessionId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}