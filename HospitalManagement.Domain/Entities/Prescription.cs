using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using HospitalManagement.Domain.Common;

namespace HospitalManagement.Domain.Entities
{
    [Table("Prescriptions")]
    public class Prescription
    {
        [Key]
        public int PrescriptionId { get; set; }
        public int MedicalRecordId { get; set; }
        public string MedicationName { get; set; } = string.Empty;
        public string Dosage { get; set; } = string.Empty;
        public string Frequency { get; set; } = string.Empty;
        public int Duration { get; set; } // Duration in days
        public string? Instructions { get; set; }
        public DateTime PrescribedDate { get; set; }
        public RefillStatus RefillStatus { get; set; } = RefillStatus.None;
        public bool IsActive { get; set; } = true;
        public DateTime CreatedDate { get; set; }

        public virtual MedicalRecord MedicalRecord { get; set; } = null!;

        [NotMapped]
        public DateTime ExpiryDate => PrescribedDate.AddDays(Duration);

        [NotMapped]
        public bool IsExpired => DateTime.UtcNow > ExpiryDate;
    }
}
