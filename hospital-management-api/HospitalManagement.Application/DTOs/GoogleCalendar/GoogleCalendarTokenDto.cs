namespace HospitalManagement.Application.DTOs.GoogleCalendar
{
    public class GoogleCalendarTokenDto
    {
        public string AccessToken { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
        public DateTime ExpiresAt { get; set; }
    }
}
