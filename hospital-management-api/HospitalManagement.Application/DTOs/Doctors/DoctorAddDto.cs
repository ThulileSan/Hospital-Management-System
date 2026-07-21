namespace HospitalManagement.Application.DTOs.Doctors
{
    public class DoctorAddDto
    {
        public int DepartmentId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string LicenseNumber { get; set; } = string.Empty;
        public string? Specialization { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public TimeSpan WorkingHoursStart { get; set; } = new TimeSpan(8, 0, 0);
        public TimeSpan WorkingHoursEnd { get; set; } = new TimeSpan(17, 0, 0);
        public int MaxDailyAppointments { get; set; } = 20;
        public DateTime HireDate { get; set; }
    }
}
