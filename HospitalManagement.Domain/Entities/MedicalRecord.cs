using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HospitalManagement.Domain.Entities
{
    [Table("MedicalRecords")]
    public class MedicalRecord
    {
        public MedicalRecord()
        {
            this.Prescriptions = new HashSet<Prescription>();
        }

        [Key]
        public int RecordId { get; set; }
        public int PatientId { get; set; }
        public int DoctorId { get; set; }
        public int? AppointmentId { get; set; }
        public DateTime VisitDate { get; set; }
        public string? ChiefComplaint { get; set; }
        public string? Diagnosis { get; set; }
        public string? Treatment { get; set; }
        public string? Notes { get; set; }
        public string? VitalSigns { get; set; }
        public decimal? Temperature { get; set; }
        public string? BloodPressure { get; set; }
        public decimal? Weight { get; set; }
        public decimal? Height { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public bool IsAmended { get; set; } = false;
        public string? AmendmentReason { get; set; }

        public virtual Patient Patient { get; set; } = null!;
        public virtual Doctor Doctor { get; set; } = null!;
        public virtual Appointment? Appointment { get; set; }
        public virtual ICollection<Prescription> Prescriptions { get; set; }

        [NotMapped]
        public bool IsComplete => !string.IsNullOrEmpty(Diagnosis) && !string.IsNullOrEmpty(Treatment);
    }
}
