using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using HospitalManagement.Application.Interfaces;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace HospitalManagement.Infrastructure.Services
{
    public class EmailService : IEmailService
    {
        private readonly bool _enabled;
        private readonly string _smtpHost;
        private readonly int _smtpPort;
        private readonly string _smtpUser;
        private readonly string _smtpPass;
        private readonly string _fromEmail;
        private readonly string _fromName;
        private readonly ILogger<EmailService> _logger;

        public EmailService(IConfiguration configuration, ILogger<EmailService> logger)
        {
            _enabled = bool.TryParse(configuration["Email:Enabled"], out var en) && en;
            _smtpHost = configuration["Email:SmtpHost"] ?? "smtp.gmail.com";
            _smtpPort = int.TryParse(configuration["Email:SmtpPort"], out var port) ? port : 587;
            _smtpUser = configuration["Email:SmtpUser"] ?? string.Empty;
            _smtpPass = configuration["Email:SmtpPass"] ?? string.Empty;
            _fromEmail = configuration["Email:FromEmail"] ?? _smtpUser;
            _fromName = configuration["Email:FromName"] ?? "MediCore Hospital";
            _logger = logger;
        }

        public bool IsEnabled => _enabled
            && !string.IsNullOrWhiteSpace(_smtpUser)
            && !string.IsNullOrWhiteSpace(_smtpPass);

        public Task<bool> SendAppointmentConfirmationAsync(
            string patientEmail,
            string patientName,
            string doctorName,
            DateTime appointmentDateTime,
            string? reason,
            CancellationToken cancellationToken = default)
        {
            var firstName = patientName.Split(' ')[0];
            var subject = "Appointment Confirmation - MediCore Hospital";
            var body =
                $"<h2>Hi {firstName},</h2>" +
                $"<p>Your appointment with <strong>{doctorName}</strong> has been confirmed.</p>" +
                $"<p><strong>Date:</strong> {appointmentDateTime:dddd, dd MMM yyyy}<br>" +
                $"<strong>Time:</strong> {appointmentDateTime:HH:mm}</p>" +
                (string.IsNullOrWhiteSpace(reason) ? string.Empty : $"<p><strong>Reason:</strong> {reason}</p>") +
                "<p>Please arrive 10 minutes before your scheduled time.</p>" +
                "<p>If you need to reschedule, please contact us.</p>" +
                "<br><p>Best regards,<br>MediCore Hospital</p>";
            return SendEmailAsync(patientEmail, patientName, subject, body, cancellationToken);
        }

        public Task<bool> SendAppointmentReminderAsync(
            string patientEmail,
            string patientName,
            string doctorName,
            DateTime appointmentDateTime,
            CancellationToken cancellationToken = default)
        {
            var firstName = patientName.Split(' ')[0];
            var subject = "Appointment Reminder - MediCore Hospital";
            var body =
                $"<h2>Reminder: Hi {firstName},</h2>" +
                $"<p>This is a reminder for your upcoming appointment with <strong>{doctorName}</strong>.</p>" +
                $"<p><strong>Date:</strong> {appointmentDateTime:dddd, dd MMM yyyy}<br>" +
                $"<strong>Time:</strong> {appointmentDateTime:HH:mm}</p>" +
                "<p>Please arrive 10 minutes before your scheduled time.</p>" +
                "<br><p>Best regards,<br>MediCore Hospital</p>";
            return SendEmailAsync(patientEmail, patientName, subject, body, cancellationToken);
        }

        private async Task<bool> SendEmailAsync(string toEmail, string toName, string subject, string htmlBody, CancellationToken cancellationToken)
        {
            if (!IsEnabled)
            {
                _logger.LogInformation("Email disabled; skipping message to {Email}.", toEmail);
                return false;
            }

            if (string.IsNullOrWhiteSpace(toEmail))
            {
                _logger.LogWarning("Empty email address; skipping email.");
                return false;
            }

            try
            {
                var message = new MimeMessage();
                message.From.Add(new MailboxAddress(_fromName, _fromEmail));
                message.To.Add(new MailboxAddress(toName, toEmail));
                message.Subject = subject;
                message.Body = new BodyBuilder { HtmlBody = htmlBody }.ToMessageBody();

                using var client = new SmtpClient();
                await client.ConnectAsync(_smtpHost, _smtpPort, SecureSocketOptions.StartTls, cancellationToken);
                await client.AuthenticateAsync(_smtpUser, _smtpPass, cancellationToken);
                await client.SendAsync(message, cancellationToken);
                await client.DisconnectAsync(true, cancellationToken);

                _logger.LogInformation("Email sent to {Email}. Subject: {Subject}", toEmail, subject);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send email to {Email}.", toEmail);
                return false;
            }
        }
    }
}
