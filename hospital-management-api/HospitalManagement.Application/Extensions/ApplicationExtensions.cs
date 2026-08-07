using Microsoft.Extensions.DependencyInjection;
using HospitalManagement.Application.UseCases.PatientUseCases;
using HospitalManagement.Application.UseCases.AppointmentUseCases;
using HospitalManagement.Application.UseCases.DoctorUseCases;
using HospitalManagement.Application.UseCases.DepartmentUseCases;
using HospitalManagement.Application.UseCases.MedicalRecordUseCases;

namespace HospitalManagement.Application.Extensions
{
    public static class ApplicationExtensions
    {
        public static void ApplicationExtension(this IServiceCollection services)
        {
            // Register Patient Use Cases
            services.AddScoped<AddPatientUseCase>();
            services.AddScoped<UpdatePatientUseCase>();
            services.AddScoped<GetPatientByIdUseCase>();
            services.AddScoped<SearchPatientsUseCase>();
            services.AddScoped<GetPatientAiSummaryUseCase>();
            services.AddScoped<CheckDrugInteractionsUseCase>();

            // Register Appointment Use Cases
            services.AddScoped<ScheduleAppointmentUseCase>();
            services.AddScoped<UpdateAppointmentUseCase>();

            // Register Doctor Use Cases
            services.AddScoped<GetAllDoctorsUseCase>();
            services.AddScoped<GetDoctorByIdUseCase>();
            services.AddScoped<GetDoctorsByDepartmentUseCase>();
            services.AddScoped<GetAvailableDoctorsUseCase>();
            services.AddScoped<AddDoctorUseCase>();

            // Register Department Use Cases
            services.AddScoped<GetAllDepartmentsUseCase>();
            services.AddScoped<GetActiveDepartmentsUseCase>();
            services.AddScoped<GetDepartmentByIdUseCase>();
            services.AddScoped<AddDepartmentUseCase>();

            // Register Medical Record Use Cases
            services.AddScoped<GetPatientMedicalRecordsUseCase>();
            services.AddScoped<GetDoctorMedicalRecordsUseCase>();
            services.AddScoped<GetMedicalRecordByAppointmentUseCase>();
            services.AddScoped<GetMedicalRecordByIdUseCase>();
            services.AddScoped<AddMedicalRecordUseCase>();

            // Register AutoMapper
            services.AddAutoMapper(typeof(ApplicationExtensions));
        }
    }
}
