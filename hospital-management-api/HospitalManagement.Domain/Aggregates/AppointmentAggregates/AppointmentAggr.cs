using HospitalManagement.Domain.Interfaces.Aggregates;
using HospitalManagement.Domain.Common.Exceptions;
using HospitalManagement.Domain.Common;
using HospitalManagement.Domain.Entities;

namespace HospitalManagement.Domain.Aggregates.AppointmentAggregates
{
    public class AppointmentAggr : IAggregateRoot
    {
        public Appointment Appointment { get; private set; }

        public AppointmentAggr(Appointment appointment)
        {
            Appointment = appointment ?? throw new ArgumentNullException(nameof(appointment));
        }

        public void StartValidation()
        {
            if (Appointment.PatientId <= 0)
            {
                throw new ValidationException("Patient ID is required.");
            }

            if (Appointment.DoctorId <= 0)
            {
                throw new ValidationException("Doctor ID is required.");
            }

            if (Appointment.AppointmentDateTime == default(DateTime))
            {
                throw new ValidationException("Appointment date and time is required.");
            }

            // Appointment must be in the future (at least 30 minutes from now)
            if (Appointment.AppointmentDateTime <= DateTime.UtcNow.AddMinutes(30))
            {
                throw new ValidationException("Appointment must be scheduled at least 30 minutes in advance.");
            }

            // Validate business hours (8 AM to 8 PM)
            var appointmentTime = Appointment.AppointmentDateTime.TimeOfDay;
            var businessStart = new TimeSpan(8, 0, 0); // 8:00 AM
            var businessEnd = new TimeSpan(20, 0, 0);  // 8:00 PM

            if (appointmentTime < businessStart || appointmentTime >= businessEnd)
            {
                throw new ValidationException("Appointments can only be scheduled between 8:00 AM and 8:00 PM.");
            }

            // Validate duration
            if (Appointment.Duration <= 0 || Appointment.Duration > 120)
            {
                throw new ValidationException("Appointment duration must be between 1 and 120 minutes.");
            }

            // Ensure duration is in 15-minute increments
            if (Appointment.Duration % 15 != 0)
            {
                throw new ValidationException("Appointment duration must be in 15-minute increments.");
            }
        }

        public void InitializeAdd()
        {
            Appointment.Status = AppointmentStatus.Scheduled;
            Appointment.CreatedDate = DateTime.UtcNow;
            
            // Set default duration if not specified
            if (Appointment.Duration == 0)
            {
                Appointment.Duration = 30; // Default 30 minutes
            }
        }

        public void ValidateStatusTransition(AppointmentStatus newStatus)
        {
            var currentStatus = Appointment.Status;

            // Define valid transitions
            var validTransitions = new Dictionary<AppointmentStatus, List<AppointmentStatus>>
            {
                { AppointmentStatus.Scheduled, new List<AppointmentStatus> { AppointmentStatus.Completed, AppointmentStatus.Cancelled, AppointmentStatus.NoShow } },
                { AppointmentStatus.Completed, new List<AppointmentStatus>() }, // Completed is immutable
                { AppointmentStatus.Cancelled, new List<AppointmentStatus>() }, // Cancelled cannot be changed
                { AppointmentStatus.NoShow, new List<AppointmentStatus>() }     // NoShow cannot be changed
            };

            if (!validTransitions[currentStatus].Contains(newStatus))
            {
                throw new BusinessRuleViolationException($"Cannot change appointment status from {currentStatus} to {newStatus}.");
            }

            // Additional validation for cancellation
            if (newStatus == AppointmentStatus.Cancelled && !Appointment.CanBeCancelled)
            {
                throw new BusinessRuleViolationException("Appointment cannot be cancelled less than 2 hours before the scheduled time.");
            }
        }

        public void UpdateStatus(AppointmentStatus newStatus)
        {
            ValidateStatusTransition(newStatus);
            Appointment.Status = newStatus;
            Appointment.UpdatedDate = DateTime.UtcNow;
        }

        public void ValidateTimeSlot(IEnumerable<Appointment> existingAppointments)
        {
            var appointmentStart = Appointment.AppointmentDateTime;
            var appointmentEnd = Appointment.EndDateTime;

            foreach (var existing in existingAppointments.Where(a => a.AppointmentId != Appointment.AppointmentId))
            {
                var existingStart = existing.AppointmentDateTime;
                var existingEnd = existing.EndDateTime;

                // Check for overlap
                if ((appointmentStart < existingEnd && appointmentEnd > existingStart))
                {
                    throw new AppointmentConflictException($"Appointment conflicts with existing appointment from {existingStart:HH:mm} to {existingEnd:HH:mm}.");
                }
            }
        }

        public void ValidateDoctorAvailability(Doctor doctor, int currentAppointmentCount)
        {
            if (!doctor.IsAvailable)
            {
                throw new BusinessRuleViolationException("Doctor is not available for appointments.");
            }

            // Check if appointment is within doctor's working hours
            var appointmentTime = Appointment.AppointmentDateTime.TimeOfDay;
            if (appointmentTime < doctor.WorkingHoursStart || appointmentTime >= doctor.WorkingHoursEnd)
            {
                throw new BusinessRuleViolationException($"Appointment is outside doctor's working hours ({doctor.WorkingHoursStart:hh\\:mm} - {doctor.WorkingHoursEnd:hh\\:mm}).");
            }

            // Check daily appointment limit
            if (currentAppointmentCount >= doctor.MaxDailyAppointments)
            {
                throw new BusinessRuleViolationException($"Doctor has reached the maximum daily appointment limit of {doctor.MaxDailyAppointments}.");
            }
        }
    }
}
