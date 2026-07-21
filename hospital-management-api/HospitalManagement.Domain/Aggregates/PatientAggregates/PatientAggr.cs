using HospitalManagement.Domain.Interfaces.Aggregates;
using HospitalManagement.Domain.Common.Exceptions;
using HospitalManagement.Domain.Entities;

namespace HospitalManagement.Domain.Aggregates.PatientAggregates
{
    public class PatientAggr : IAggregateRoot
    {
        public Patient Patient { get; private set; }

        public PatientAggr(Patient patient)
        {
            Patient = patient ?? throw new ArgumentNullException(nameof(patient));
        }

        public void StartValidation()
        {
            if (string.IsNullOrEmpty(Patient.FirstName))
            {
                throw new ValidationException("Patient First Name is required.");
            }

            if (string.IsNullOrEmpty(Patient.LastName))
            {
                throw new ValidationException("Patient Last Name is required.");
            }

            if (Patient.DateOfBirth == default(DateTime))
            {
                throw new ValidationException("Patient Date of Birth is required.");
            }

            if (Patient.DateOfBirth > DateTime.UtcNow)
            {
                throw new ValidationException("Patient Date of Birth cannot be in the future.");
            }

            // Validate guardian information for minors
            if (Patient.RequiresGuardian)
            {
                if (string.IsNullOrEmpty(Patient.GuardianName))
                {
                    throw new ValidationException("Guardian Name is required for patients under 18.");
                }

                if (string.IsNullOrEmpty(Patient.GuardianPhone))
                {
                    throw new ValidationException("Guardian Phone is required for patients under 18.");
                }

                if (string.IsNullOrEmpty(Patient.GuardianRelationship))
                {
                    throw new ValidationException("Guardian Relationship is required for patients under 18.");
                }
            }

            // Validate email format if provided
            if (!string.IsNullOrEmpty(Patient.Email) && !IsValidEmail(Patient.Email))
            {
                throw new ValidationException("Invalid email format.");
            }
        }

        public void InitializeAdd()
        {
            Patient.UniqueId = Guid.NewGuid();
            Patient.RegistrationDate = DateTime.UtcNow;
            Patient.IsActive = true;
        }

        public void InitializeUpdate()
        {
            // Any update-specific initialization logic
            // For now, just ensure the patient remains active unless explicitly deactivated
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
