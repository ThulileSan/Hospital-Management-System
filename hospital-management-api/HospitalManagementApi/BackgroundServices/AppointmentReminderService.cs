using HospitalManagement.Application.Interfaces;
using HospitalManagement.Domain.Interfaces.Repositories;

namespace HospitalManagementApi.BackgroundServices
{
    public class AppointmentReminderService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly IConfiguration _configuration;
        private readonly ILogger<AppointmentReminderService> _logger;

        public AppointmentReminderService(
            IServiceScopeFactory scopeFactory,
            IConfiguration configuration,
            ILogger<AppointmentReminderService> logger)
        {
            _scopeFactory = scopeFactory;
            _configuration = configuration;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var enabled = _configuration.GetValue<bool>("Email:Enabled");
            if (!enabled)
            {
                _logger.LogInformation("Email disabled; AppointmentReminderService will not run.");
                return;
            }

            var pollMinutes = _configuration.GetValue<int?>("Email:PollIntervalMinutes") ?? 15;
            var reminderHours = _configuration.GetValue<int?>("Email:ReminderHoursBefore") ?? 24;
            var interval = TimeSpan.FromMinutes(Math.Max(1, pollMinutes));

            _logger.LogInformation(
                "AppointmentReminderService started. Polling every {Minutes} min, reminding {Hours}h before.",
                pollMinutes, reminderHours);

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await ProcessRemindersAsync(reminderHours, pollMinutes, stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error while processing appointment reminders.");
                }

                await Task.Delay(interval, stoppingToken);
            }
        }

        private async Task ProcessRemindersAsync(int reminderHours, int pollMinutes, CancellationToken cancellationToken)
        {
            using var scope = _scopeFactory.CreateScope();
            var appointmentRepository = scope.ServiceProvider.GetRequiredService<IAppointmentRepository>();
            var emailService = scope.ServiceProvider.GetRequiredService<IEmailService>();

            if (!emailService.IsEnabled)
                return;

            // Reminder window: appointments starting ~reminderHours from now,
            // within the current polling window so each appointment is caught once.
            var now = DateTime.Now;
            var windowStart = now.AddHours(reminderHours);
            var windowEnd = windowStart.AddMinutes(pollMinutes);

            var dueAppointments = await appointmentRepository.GetAppointmentsNeedingReminderAsync(
                windowStart, windowEnd, cancellationToken);

            foreach (var appointment in dueAppointments)
            {
                if (appointment.Patient == null || string.IsNullOrWhiteSpace(appointment.Patient.Email))
                    continue;

                var sent = await emailService.SendAppointmentReminderAsync(
                    appointment.Patient.Email,
                    appointment.Patient.FullName,
                    appointment.Doctor?.DisplayName ?? "your doctor",
                    appointment.AppointmentDateTime,
                    cancellationToken);

                if (sent)
                {
                    appointment.ReminderSent = true;
                    await appointmentRepository.UpdateAsync(appointment, cancellationToken);
                    _logger.LogInformation("Reminder sent for appointment {Id}.", appointment.AppointmentId);
                }
            }
        }
    }
}
