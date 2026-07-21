namespace HospitalManagement.Application.DTOs.Appointments
{
    public class AppointmentAddDto
    {
        public int PatientId { get; set; }
        public int DoctorId { get; set; }
        public DateTime AppointmentDateTime { get; set; }
        public int Duration { get; set; } = 30; // Default 30 minutes
        public string? Reason { get; set; }
        public string? Notes { get; set; }
    }
}
