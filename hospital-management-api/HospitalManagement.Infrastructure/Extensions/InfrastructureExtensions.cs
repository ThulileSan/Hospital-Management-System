using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using HospitalManagement.Domain.Interfaces.Repositories;
using HospitalManagement.Application.Interfaces;
using HospitalManagement.Infrastructure.Data;
using HospitalManagement.Infrastructure.Repositories;
using HospitalManagement.Infrastructure.Services;

namespace HospitalManagement.Infrastructure.Extensions
{
    public static class InfrastructureExtensions
    {
        public static void InfrastructureExtension(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<HospitalContext>(options =>
            {
                options.UseSqlServer(configuration.GetConnectionString("HospitalDB"));
            });

            services.AddTransient(typeof(IRepository<>), typeof(RepositoryBase<>));
            services.AddScoped<IPatientRepository, PatientRepository>();
            services.AddScoped<IDoctorRepository, DoctorRepository>();
            services.AddScoped<IAppointmentRepository, AppointmentRepository>();
            services.AddScoped<IMedicalRecordRepository, MedicalRecordRepository>();
            services.AddScoped<IPrescriptionRepository, PrescriptionRepository>();
            services.AddScoped<IDepartmentRepository, DepartmentRepository>();
            services.AddScoped<IGoogleCalendarTokenRepository, GoogleCalendarTokenRepository>();
            services.AddScoped<IGoogleCalendarService, GoogleCalendarService>();
            services.AddScoped<IEmailService, EmailService>();
            services.AddHttpClient<IAiService, AiService>();
        }
    }
}
