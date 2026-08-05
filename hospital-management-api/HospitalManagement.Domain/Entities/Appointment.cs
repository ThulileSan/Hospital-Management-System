using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using HospitalManagement.Domain.Common;

namespace HospitalManagement.Domain.Entities
{
    [Table("Appointments")]
    public class Appointment
    {
        [Key]
        public int AppointmentId { get; set; }
        public int PatientId { get; set; }
        public int DoctorId { get; set; }
        public DateTime AppointmentDateTime { get; set; }
        public int Duration { get; set; } = 30; // Default 30 minutes
        public AppointmentStatus Status { get; set; } = AppointmentStatus.Scheduled;
        public string? Reason { get; set; }
        public string? Notes { get; set; }
        public string? GoogleEventId { get; set; }
        public bool ConfirmationSent { get; set; }
        public bool ReminderSent { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }

        public virtual Patient Patient { get; set; } = null!;
        public virtual Doctor Doctor { get; set; } = null!;
        public virtual MedicalRecord? MedicalRecord { get; set; }

        [NotMapped]
        public DateTime EndDateTime => AppointmentDateTime.AddMinutes(Duration);

        [NotMapped]
        public bool IsCompleted => Status == AppointmentStatus.Completed;

        [NotMapped]
        public bool CanBeCancelled => Status == AppointmentStatus.Scheduled && 
                                     AppointmentDateTime > DateTime.UtcNow.AddHours(2);

        [NotMapped]
        public bool IsUpcoming => Status == AppointmentStatus.Scheduled && 
                                 AppointmentDateTime > DateTime.UtcNow;
    }
}
