using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DiskPulse.Session
{
    class MainDbContext : DbContext
    {
        public DbSet<Models.StorageNode> StorageNodes { get; set; } = null!;
        public DbSet<Models.SizeHistory> SizeHistories { get; set; } = null!;
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=DiskPulse.db");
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
                new Models.SizeHistory { Id = 1, StorageNodeId = 1, SizeBytes = 1000000000, RecordedAt = DateTime.Now.AddDays(-1) },
                new Models.SizeHistory { Id = 2, StorageNodeId = 1, SizeBytes = 1100000000, RecordedAt = DateTime.Now },
                new Models.SizeHistory { Id = 3, StorageNodeId = 2, SizeBytes = 2000000000, RecordedAt = DateTime.Now.AddDays(-1) },
                new Models.SizeHistory { Id = 4, StorageNodeId = 2, SizeBytes = 2100000000, RecordedAt = DateTime.Now },
                new Models.SizeHistory { Id = 5, StorageNodeId = 3, SizeBytes = 500000000, RecordedAt = DateTime.Now.AddDays(-1) },
                new Models.SizeHistory { Id = 6, StorageNodeId = 3, SizeBytes = 600000000, RecordedAt = DateTime.Now }
            );
        }
    }
}
