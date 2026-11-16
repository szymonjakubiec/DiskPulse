namespace DiskPulse.Models
{
    public class SizeHistory
    {
        public int Id { get; set; }
        public long SizeBytes { get; set; }
        public int StorageNodeId { get; set; }
        public StorageNode StorageNode { get; set; } = null!;
        public DateTime RecordedAt { get; set; }
    }
}