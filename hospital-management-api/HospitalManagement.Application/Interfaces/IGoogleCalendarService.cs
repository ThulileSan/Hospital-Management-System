using HospitalManagement.Application.DTOs.GoogleCalendar;

namespace HospitalManagement.Application.Interfaces
{
    public interface IGoogleCalendarService
    {
        string GetAuthorizationUrl(int doctorId);
        Task<GoogleCalendarTokenDto> ExchangeCodeForTokenAsync(string code, int doctorId, CancellationToken cancellationToken = default);
        Task<string?> CreateAppointmentEventAsync(int doctorId, string patientName, string doctorName, DateTime startTime, int durationMinutes, string? reason, CancellationToken cancellationToken = default);
        Task UpdateAppointmentEventAsync(int doctorId, string googleEventId, string patientName, string doctorName, DateTime startTime, int durationMinutes, string? reason, CancellationToken cancellationToken = default);
        Task DeleteAppointmentEventAsync(int doctorId, string googleEventId, CancellationToken cancellationToken = default);
        Task<bool> IsDoctorConnectedAsync(int doctorId, CancellationToken cancellationToken = default);
        Task DisconnectAsync(int doctorId, CancellationToken cancellationToken = default);
    }
}
