using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HospitalManagement.Domain.Entities
{
    [Table("Doctors")]
    public class Doctor
    {
        public Doctor()
        {
            this.Appointments = new HashSet<Appointment>();
            this.MedicalRecords = new HashSet<MedicalRecord>();
        }

        [Key]
        public int DoctorId { get; set; }
        public Guid UniqueId { get; set; }
        public int DepartmentId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string LicenseNumber { get; set; } = string.Empty;
        public string? Specialization { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public TimeSpan WorkingHoursStart { get; set; } = new TimeSpan(8, 0, 0); // 8:00 AM
        public TimeSpan WorkingHoursEnd { get; set; } = new TimeSpan(17, 0, 0); // 5:00 PM
        public int MaxDailyAppointments { get; set; } = 20;
        public bool IsAvailable { get; set; } = true;
        public DateTime HireDate { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsActive { get; set; }

        public virtual Department Department { get; set; } = null!;
        public virtual ICollection<Appointment> Appointments { get; set; }
        public virtual ICollection<MedicalRecord> MedicalRecords { get; set; }

        [NotMapped]
        public string FullName => $"{FirstName} {LastName}";

        [NotMapped]
        public string DisplayName => $"Dr. {FullName}";
    }
}
