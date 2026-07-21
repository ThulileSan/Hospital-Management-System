namespace HospitalManagement.Application.DTOs.Doctors
{
    public class DoctorUpdateDto
    {
        public int DepartmentId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string? Specialization { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public TimeSpan WorkingHoursStart { get; set; }
        public TimeSpan WorkingHoursEnd { get; set; }
        public int MaxDailyAppointments { get; set; }
        public bool IsAvailable { get; set; }
        public bool IsActive { get; set; }
    }
}
