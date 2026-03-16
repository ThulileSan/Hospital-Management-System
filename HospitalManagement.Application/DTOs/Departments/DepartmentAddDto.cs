namespace HospitalManagement.Application.DTOs.Departments
{
    public class DepartmentAddDto
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public int? HeadDoctorId { get; set; }
    }
}
