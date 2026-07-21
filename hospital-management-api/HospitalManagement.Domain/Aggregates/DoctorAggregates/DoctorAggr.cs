using HospitalManagement.Domain.Interfaces.Aggregates;
using HospitalManagement.Domain.Common.Exceptions;
using HospitalManagement.Domain.Entities;

namespace HospitalManagement.Domain.Aggregates.DoctorAggregates
{
    public class DoctorAggr : IAggregateRoot
    {
        public Doctor Doctor { get; private set; }

        public DoctorAggr(Doctor doctor)
        {
            Doctor = doctor ?? throw new ArgumentNullException(nameof(doctor));
        }

        public void StartValidation()
        {
            if (string.IsNullOrEmpty(Doctor.FirstName))
            {
                throw new ValidationException("Doctor First Name is required.");
            }

            if (string.IsNullOrEmpty(Doctor.LastName))
            {
                throw new ValidationException("Doctor Last Name is required.");
            }

            if (string.IsNullOrEmpty(Doctor.LicenseNumber))
            {
                throw new ValidationException("Doctor License Number is required.");
            }

            if (Doctor.DepartmentId <= 0)
            {
                throw new ValidationException("Doctor must be assigned to a department.");
            }

            if (Doctor.HireDate == default(DateTime))
            {
                throw new ValidationException("Doctor Hire Date is required.");
            }

            if (Doctor.HireDate > DateTime.UtcNow)
            {
                throw new ValidationException("Doctor Hire Date cannot be in the future.");
            }

            // Validate working hours
            if (Doctor.WorkingHoursStart >= Doctor.WorkingHoursEnd)
            {
                throw new ValidationException("Working hours start time must be before end time.");
            }

            // Validate max daily appointments
            if (Doctor.MaxDailyAppointments <= 0 || Doctor.MaxDailyAppointments > 50)
            {
                throw new ValidationException("Max daily appointments must be between 1 and 50.");
            }

            // Validate email format if provided
            if (!string.IsNullOrEmpty(Doctor.Email) && !IsValidEmail(Doctor.Email))
            {
                throw new ValidationException("Invalid email format.");
            }
        }

        public void InitializeAdd()
        {
            Doctor.UniqueId = Guid.NewGuid();
            Doctor.CreatedDate = DateTime.UtcNow;
            Doctor.IsActive = true;
            Doctor.IsAvailable = true;

            // Set default working hours if not specified
            if (Doctor.WorkingHoursStart == default(TimeSpan))
            {
                Doctor.WorkingHoursStart = new TimeSpan(8, 0, 0); // 8:00 AM
            }

            if (Doctor.WorkingHoursEnd == default(TimeSpan))
            {
                Doctor.WorkingHoursEnd = new TimeSpan(17, 0, 0); // 5:00 PM
            }

            // Set default max appointments if not specified
            if (Doctor.MaxDailyAppointments == 0)
            {
                Doctor.MaxDailyAppointments = 20;
            }
        }

        public void InitializeUpdate()
        {
            // Any update-specific initialization logic
        }

        public void ValidateScheduleChange(TimeSpan newStart, TimeSpan newEnd, IEnumerable<Appointment> existingAppointments)
        {
            if (newStart >= newEnd)
            {
                throw new ValidationException("Working hours start time must be before end time.");
            }

            // Check if any existing appointments fall outside new working hours
            var conflictingAppointments = existingAppointments
                .Where(a => a.Status == Common.AppointmentStatus.Scheduled)
                .Where(a => a.AppointmentDateTime.TimeOfDay < newStart || a.AppointmentDateTime.TimeOfDay >= newEnd)
                .ToList();

            if (conflictingAppointments.Any())
            {
                throw new BusinessRuleViolationException($"Cannot change working hours. {conflictingAppointments.Count} scheduled appointments fall outside the new working hours.");
            }
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }
    }
}
