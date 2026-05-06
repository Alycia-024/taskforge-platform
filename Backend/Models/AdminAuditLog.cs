namespace TaskForge.Backend.Models
{
    public class AdminAuditLog
    {
        public int AdminAuditLogId { get; set; }

        public string Action { get; set; }
        public string Entity { get; set; }
        public int? EntityId { get; set; }

        public string PerformedBy { get; set; } // Admin email or name
        public DateTime PerformedAt { get; set; }

        public string Details { get; set; }
    }
}
