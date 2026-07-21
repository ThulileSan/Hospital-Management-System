using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HospitalManagement.Domain.Entities
{
    [Table("Departments")]
    public class Department
    {
        public Department()
        {
            this.Doctors = new HashSet<Doctor>();
        }

        [Key]
        public int DepartmentId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Location { get; set; }
        public int? HeadDoctorId { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }

        public virtual ICollection<Doctor> Doctors { get; set; }
        public virtual Doctor? HeadDoctor { get; set; }
    }
}
