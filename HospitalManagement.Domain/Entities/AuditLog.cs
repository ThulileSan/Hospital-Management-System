using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HospitalManagement.Domain.Entities
{
    [Table("AuditLogs")]
    public class AuditLog
    {
        [Key]
        public int AuditId { get; set; }
        public string EntityName { get; set; } = string.Empty;
        public string EntityId { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty; // Created, Updated, Deleted
        public string? OldValues { get; set; } // JSON
        public string? NewValues { get; set; } // JSON
        public string PerformedBy { get; set; } = string.Empty;
        public DateTime PerformedAt { get; set; }
        public string? IPAddress { get; set; }
        public string? UserAgent { get; set; }
    }
}
