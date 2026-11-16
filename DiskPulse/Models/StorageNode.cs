using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DiskPulse.Models
{
    public class StorageNode
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public NodeType Type { get; set; }
        public string FullPath { get; set; } = null!;
        public long CurrentSizeBytes { get; set; }
        public ICollection<SizeHistory> History { get; set; } = new List<SizeHistory>();
    }
}
