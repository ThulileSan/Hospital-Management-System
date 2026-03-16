using HospitalManagement.Application.DTOs.Appointments;
using HospitalManagement.Domain.Common;
using HospitalManagement.Domain.Entities;

namespace HospitalManagement.Tests.AppointmentUseCasesTests.Helpers
{
    public static class AppointmentTestHelper
    {
        public static Appointment GetAppointmentTestData()
        {
            return new Appointment
            {
                PatientId = 1,
                DoctorId = 1,
                AppointmentDateTime = new DateTime(2024, 3, 20, 14, 30, 0),
                Duration = 30,
                Status = AppointmentStatus.Scheduled,
                Reason = "Regular checkup",
                Notes = "Patient reports mild chest pain"
            };
        }

        public static Appointment GetReturnAppointmentTestData()
        {
            return new Appointment
            {
                AppointmentId = 1,
                PatientId = 1,
                DoctorId = 1,
                AppointmentDateTime = new DateTime(2024, 3, 20, 14, 30, 0),
                Duration = 30,
                Status = AppointmentStatus.Scheduled,
                Reason = "Regular checkup",
                Notes = "Patient reports mild chest pain",
                CreatedDate = DateTime.UtcNow,
                Patient = GetPatientForAppointment(),
                Doctor = GetDoctorForAppointment()
            };
        }

        public static AppointmentAddDto GetAppointmentAddDtoTestData()
        {
            return new AppointmentAddDto
            {
                PatientId = 1,
                DoctorId = 1,
                AppointmentDateTime = new DateTime(2024, 3, 20, 14, 30, 0),
                Duration = 30,
                Reason = "Regular checkup",
                Notes = "Patient reports mild chest pain"
            };
        }

        public static AppointmentUpdateDto GetAppointmentUpdateDtoTestData()
        {
            return new AppointmentUpdateDto
            {
                AppointmentDateTime = new DateTime(2024, 3, 21, 15, 0, 0),
                Duration = 45,
                Status = AppointmentStatus.Completed,
                Reason = "Follow-up checkup",
                Notes = "Patient feeling better"
            };
        }

        public static AppointmentDto GetAppointmentDtoTestData()
        {
            return new AppointmentDto
            {
                AppointmentId = 1,
                PatientId = 1,
                DoctorId = 1,
                PatientName = "John Doe",
                DoctorName = "Dr. Sarah Johnson",
                AppointmentDateTime = new DateTime(2024, 3, 20, 14, 30, 0),
                Duration = 30,
                Status = AppointmentStatus.Scheduled,
                Reason = "Regular checkup",
                Notes = "Patient reports mild chest pain",
                CreatedDate = DateTime.UtcNow
            };
        }

        public static Patient GetPatientForAppointment()
        {
            return new Patient
            {
                PatientId = 1,
                FirstName = "John",
                LastName = "Doe",
                Email = "john.doe@email.com",
                Phone = "+1-555-0123",
                IsActive = true
            };
        }

        public static Doctor GetDoctorForAppointment()
        {
            return new Doctor
            {
                DoctorId = 1,
                FirstName = "Sarah",
                LastName = "Johnson",
                Email = "dr.johnson@hospital.com",
                Phone = "+1-555-0200",
                Specialization = "Cardiology",
                IsActive = true,
                IsAvailable = true,
                MaxDailyAppointments = 25
            };
        }

        public static List<Appointment> GetExistingAppointmentsForDoctor()
        {
            return new List<Appointment>
            {
                new Appointment
                {
                    AppointmentId = 2,
                    DoctorId = 1,
                    PatientId = 2,
                    AppointmentDateTime = new DateTime(2024, 3, 20, 13, 0, 0),
                    Duration = 30,
                    Status = AppointmentStatus.Scheduled
                }
            };
        }

        public static List<Appointment> GetEmptyAppointmentsList()
        {
            return new List<Appointment>();
        }
    }
}
