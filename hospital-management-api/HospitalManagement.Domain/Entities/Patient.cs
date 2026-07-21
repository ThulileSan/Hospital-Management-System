using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using HospitalManagement.Domain.Common;
using HospitalManagement.Domain.ValueObjects;

namespace HospitalManagement.Domain.Entities
{
    [Table("Patients")]
    public class Patient
    {
        public Patient()
        {
            this.Appointments = new HashSet<Appointment>();
            this.MedicalRecords = new HashSet<MedicalRecord>();
        }

        [Key]
        public int PatientId { get; set; }
        public Guid UniqueId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public Gender Gender { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
        public BloodType? BloodType { get; set; }
        public string? Allergies { get; set; }
        public string? EmergencyContactName { get; set; }
        public string? EmergencyContactPhone { get; set; }
        public string? EmergencyContactRelationship { get; set; }
        public string? GuardianName { get; set; }
        public string? GuardianPhone { get; set; }
        public string? GuardianRelationship { get; set; }
        public DateTime RegistrationDate { get; set; }
        public bool IsActive { get; set; }

        public virtual ICollection<Appointment> Appointments { get; set; }
        public virtual ICollection<MedicalRecord> MedicalRecords { get; set; }

        [NotMapped]
        public string FullName => $"{FirstName} {LastName}";

        [NotMapped]
        public int Age
        {
            get
            {
                var age = DateTime.UtcNow.Year - DateOfBirth.Year;
                if (DateTime.UtcNow.DayOfYear < DateOfBirth.DayOfYear)
                    age--;
                return age;
            }
        }

        [NotMapped]
        public bool RequiresGuardian => Age < 18;

        [NotMapped]
        public GuardianInfo GuardianInfo
        {
            get => new GuardianInfo
            {
                GuardianName = this.GuardianName,
                GuardianPhone = this.GuardianPhone,
                GuardianRelationship = this.GuardianRelationship
            };
            set
            {
                this.GuardianName = value?.GuardianName;
                this.GuardianPhone = value?.GuardianPhone;
                this.GuardianRelationship = value?.GuardianRelationship;
            }
        }
    }
}
