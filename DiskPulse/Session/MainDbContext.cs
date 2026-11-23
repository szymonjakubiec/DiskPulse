using Microsoft.EntityFrameworkCore;
using System.IO;

namespace DiskPulse.Session
{
    class MainDbContext : DbContext
    {
        public DbSet<Models.StorageNode> StorageNodes { get; set; } = null!;
        public DbSet<Models.SizeHistory> SizeHistories { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var dbDirectory = Path.Combine(
                AppContext.BaseDirectory,
                "Database");

            Directory.CreateDirectory(dbDirectory);
            var dbPath = Path.Combine(
                dbDirectory,
                "DiskPulse.db");

            optionsBuilder.UseSqlite($"Data Source={dbPath}");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Models.SizeHistory>()
                .HasOne(h => h.StorageNode)
                .WithMany(n => n.History)
                .HasForeignKey(h => h.StorageNodeId);

            modelBuilder.Entity<Models.StorageNode>().HasData(
                new Models.StorageNode { Id = 1, Name = "Disk C", Type = Models.NodeType.Disk, FullPath = "C:\\", CurrentSizeBytes = 1000000000 },
                new Models.StorageNode { Id = 2, Name = "Disk D", Type = Models.NodeType.Disk, FullPath = "D:\\", CurrentSizeBytes = 2000000000 },
                new Models.StorageNode { Id = 3, Name = "Desktop", Type = Models.NodeType.Directory, FullPath = "C:\\Users\\User\\Desktop", CurrentSizeBytes = 500000000 }
            );

            modelBuilder.Entity<Models.SizeHistory>().HasData(
                new Models.SizeHistory { Id = 1, StorageNodeId = 1, SizeBytes = 1000000000, RecordedAt = new DateTime(2026, 11, 20, 18, 0, 0) },
                new Models.SizeHistory { Id = 2, StorageNodeId = 1, SizeBytes = 1100000000, RecordedAt = new DateTime(2026, 11, 21, 19, 15, 0) },
                new Models.SizeHistory { Id = 3, StorageNodeId = 2, SizeBytes = 2000000000, RecordedAt = new DateTime(2026, 11, 20, 20, 10, 0) },
                new Models.SizeHistory { Id = 4, StorageNodeId = 2, SizeBytes = 2100000000, RecordedAt = new DateTime(2026, 11, 21, 19, 0, 0) },
                new Models.SizeHistory { Id = 5, StorageNodeId = 3, SizeBytes = 500000000, RecordedAt = new DateTime(2026, 11, 20, 15, 0, 0) },
                new Models.SizeHistory { Id = 6, StorageNodeId = 3, SizeBytes = 600000000, RecordedAt = new DateTime(2026, 11, 21, 16, 0, 0) }
            );
        }
    }
}
