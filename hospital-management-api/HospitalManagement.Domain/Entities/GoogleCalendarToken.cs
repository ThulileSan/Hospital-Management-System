using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HospitalManagement.Domain.Entities
{
    [Table("GoogleCalendarTokens")]
    public class GoogleCalendarToken
    {
        [Key]
        public int Id { get; set; }
        public int DoctorId { get; set; }
        public string AccessToken { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
        public DateTime ExpiresAt { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }

        public virtual Doctor Doctor { get; set; } = null!;
    }
}
