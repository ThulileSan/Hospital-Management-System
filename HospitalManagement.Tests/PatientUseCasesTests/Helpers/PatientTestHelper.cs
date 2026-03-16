using HospitalManagement.Application.DTOs.Patients;
using HospitalManagement.Domain.Common;
using HospitalManagement.Domain.Entities;

namespace HospitalManagement.Tests.PatientUseCasesTests.Helpers
{
    public static class PatientTestHelper
    {
        public static Patient GetPatientTestData()
        {
            return new Patient
            {
                FirstName = "John",
                LastName = "Doe",
                DateOfBirth = new DateTime(1985, 3, 15),
                Gender = Gender.Male,
                Phone = "+1-555-0123",
                Email = "john.doe@email.com",
                Address = "123 Main St, City, State 12345",
                BloodType = BloodType.OPositive,
                Allergies = "Penicillin, Peanuts",
                EmergencyContactName = "Jane Doe",
                EmergencyContactPhone = "+1-555-0124",
                EmergencyContactRelationship = "Spouse"
            };
        }

        public static Patient GetReturnPatientTestData()
        {
            return new Patient
            {
                PatientId = 1,
                UniqueId = Guid.NewGuid(),
                FirstName = "John",
                LastName = "Doe",
                DateOfBirth = new DateTime(1985, 3, 15),
                Gender = Gender.Male,
                Phone = "+1-555-0123",
                Email = "john.doe@email.com",
                Address = "123 Main St, City, State 12345",
                BloodType = BloodType.OPositive,
                Allergies = "Penicillin, Peanuts",
                EmergencyContactName = "Jane Doe",
                EmergencyContactPhone = "+1-555-0124",
                EmergencyContactRelationship = "Spouse",
                IsActive = true,
                RegistrationDate = DateTime.UtcNow,
                Appointments = new List<Appointment>(),
                MedicalRecords = new List<MedicalRecord>()
            };
        }

        public static PatientAddDto GetPatientAddDtoTestData()
        {
            return new PatientAddDto
            {
                FirstName = "John",
                LastName = "Doe",
                DateOfBirth = new DateTime(1985, 3, 15),
                Gender = Gender.Male,
                Phone = "+1-555-0123",
                Email = "john.doe@email.com",
                Address = "123 Main St, City, State 12345",
                BloodType = BloodType.OPositive,
                Allergies = "Penicillin, Peanuts",
                EmergencyContactName = "Jane Doe",
                EmergencyContactPhone = "+1-555-0124",
                EmergencyContactRelationship = "Spouse"
            };
        }

        public static PatientUpdateDto GetPatientUpdateDtoTestData()
        {
            return new PatientUpdateDto
            {
                FirstName = "John Updated",
                LastName = "Doe Updated",
                Phone = "+1-555-9999",
                Email = "john.updated@email.com",
                Address = "456 Updated St, City, State 54321",
                Allergies = "Penicillin, Peanuts, Shellfish",
                EmergencyContactName = "Jane Updated",
                EmergencyContactPhone = "+1-555-8888",
                EmergencyContactRelationship = "Spouse"
            };
        }

        public static PatientDto GetPatientDtoTestData()
        {
            return new PatientDto
            {
                PatientId = 1,
                UniqueId = Guid.NewGuid(),
                FirstName = "John",
                LastName = "Doe",
                FullName = "John Doe",
                DateOfBirth = new DateTime(1985, 3, 15),
                Age = 39,
                Gender = Gender.Male,
                Phone = "+1-555-0123",
                Email = "john.doe@email.com",
                Address = "123 Main St, City, State 12345",
                BloodType = BloodType.OPositive,
                Allergies = "Penicillin, Peanuts",
                EmergencyContactName = "Jane Doe",
                EmergencyContactPhone = "+1-555-0124",
                EmergencyContactRelationship = "Spouse",
                IsActive = true,
                RegistrationDate = DateTime.UtcNow
            };
        }

        public static List<Patient> GetPatientsListTestData()
        {
            return new List<Patient>
            {
                new Patient
                {
                    PatientId = 1,
                    UniqueId = Guid.NewGuid(),
                    FirstName = "John",
                    LastName = "Doe",
                    DateOfBirth = new DateTime(1985, 3, 15),
                    Gender = Gender.Male,
                    Phone = "+1-555-0123",
                    Email = "john.doe@email.com",
                    IsActive = true,
                    RegistrationDate = DateTime.UtcNow,
                    Appointments = new List<Appointment>(),
                    MedicalRecords = new List<MedicalRecord>()
                },
                new Patient
                {
                    PatientId = 2,
                    UniqueId = Guid.NewGuid(),
                    FirstName = "Jane",
                    LastName = "Smith",
                    DateOfBirth = new DateTime(1990, 7, 22),
                    Gender = Gender.Female,
                    Phone = "+1-555-0456",
                    Email = "jane.smith@email.com",
                    IsActive = true,
                    RegistrationDate = DateTime.UtcNow,
                    Appointments = new List<Appointment>(),
                    MedicalRecords = new List<MedicalRecord>()
                }
            };
        }

        public static PatientSearchDto GetPatientSearchDtoTestData()
        {
            return new PatientSearchDto
            {
                SearchTerm = "John"
            };
        }

        public static PatientSearchDto GetEmptyPatientSearchDtoTestData()
        {
            return new PatientSearchDto
            {
                SearchTerm = ""
            };
        }
    }
}
