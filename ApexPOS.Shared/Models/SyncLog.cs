using System;

namespace ApexPOS.Shared.Models
{
    public class SyncLog
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string EntityName { get; set; } = string.Empty;
        public Guid EntityId { get; set; }
        public string Operation { get; set; } = string.Empty; // Create, Update, Delete
        public DateTime SyncTime { get; set; } = DateTime.UtcNow;
        public bool IsSynced { get; set; }
    }
}
