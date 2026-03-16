namespace HospitalManagement.Application.DTOs.Departments
{
    public class DepartmentDto
    {
        public int DepartmentId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public int? HeadDoctorId { get; set; }
        public string? HeadDoctorName { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public int DoctorCount { get; set; }
    }
}
