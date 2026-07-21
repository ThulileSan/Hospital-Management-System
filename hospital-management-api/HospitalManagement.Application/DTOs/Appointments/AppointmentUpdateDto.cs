using HospitalManagement.Domain.Common;

namespace HospitalManagement.Application.DTOs.Appointments
{
    public class AppointmentUpdateDto
    {
        public DateTime AppointmentDateTime { get; set; }
        public int Duration { get; set; }
        public AppointmentStatus Status { get; set; }
        public string? Reason { get; set; }
        public string? Notes { get; set; }
    }
}
