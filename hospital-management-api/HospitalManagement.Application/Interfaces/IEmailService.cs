namespace HospitalManagement.Application.Interfaces
{
    public interface IEmailService
    {
        bool IsEnabled { get; }

        Task<bool> SendAppointmentConfirmationAsync(
            string patientEmail,
            string patientName,
            string doctorName,
            DateTime appointmentDateTime,
            string? reason,
            CancellationToken cancellationToken = default);

        Task<bool> SendAppointmentReminderAsync(
            string patientEmail,
            string patientName,
            string doctorName,
            DateTime appointmentDateTime,
            CancellationToken cancellationToken = default);
    }
}
