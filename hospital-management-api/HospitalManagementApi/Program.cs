using Serilog;
using HospitalManagement.Application.Extensions;
using HospitalManagement.Infrastructure.Extensions;
using HospitalManagementApi.Shared.Helpers;
using HospitalManagementApi.BackgroundServices;

var builder = WebApplication.CreateBuilder(args);

// Remove hardcoded port configuration to allow Visual Studio launch settings to work

//Add support to logging with SERILOG
builder.Host.UseSerilog((context, configuration) =>
    configuration.ReadFrom.Configuration(context.Configuration));

// Add services to the container.
builder.Services.AddCors(options =>
{
    options.AddPolicy("CorsPolicy",
        builder => builder.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

builder.Services.ApplicationExtension();
builder.Services.InfrastructureExtension(builder.Configuration);

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddResponseCaching(); //Redis cache
builder.Services.AddHealthChecks();

// Background service for WhatsApp appointment reminders
builder.Services.AddHostedService<AppointmentReminderService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseCors("CorsPolicy");

app.UseSwagger();
app.UseSwaggerUI();

// Comment out HTTPS redirection for local development
// app.UseHttpsRedirection();

//Add support to logging request with SERILOG
app.UseSerilogRequestLogging();

app.UseMiddleware<ErrorHandlerMiddleware>();

app.UseAuthorization();

app.MapControllers();
//redis cache
app.UseResponseCaching();

app.MapHealthChecks("/liveness");

app.Run();
