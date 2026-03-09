using Microsoft.Extensions.DependencyInjection;
using HospitalManagement.Application.UseCases.PatientUseCases;
using HospitalManagement.Application.UseCases.AppointmentUseCases;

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

            // Register Appointment Use Cases
            services.AddScoped<ScheduleAppointmentUseCase>();
            services.AddScoped<UpdateAppointmentUseCase>();

            // Register AutoMapper
            services.AddAutoMapper(typeof(ApplicationExtensions));
        }
    }
}
