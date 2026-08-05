using AutoMapper;
using HospitalManagement.Application.DTOs.Appointments;
using HospitalManagement.Application.Interfaces;
using HospitalManagement.Domain.Aggregates.AppointmentAggregates;
using HospitalManagement.Domain.Common.Exceptions;
using HospitalManagement.Domain.Entities;
using HospitalManagement.Domain.Interfaces.Repositories;

namespace HospitalManagement.Application.UseCases.AppointmentUseCases
{
    public class ScheduleAppointmentUseCase
    {
        private readonly IAppointmentRepository _appointmentRepository;
        private readonly IPatientRepository _patientRepository;
        private readonly IDoctorRepository _doctorRepository;
        private readonly IGoogleCalendarService _googleCalendarService;
        private readonly IEmailService _emailService;
        private readonly IMapper _mapper;

        public ScheduleAppointmentUseCase(
            IAppointmentRepository appointmentRepository,
            IPatientRepository patientRepository,
            IDoctorRepository doctorRepository,
            IGoogleCalendarService googleCalendarService,
            IEmailService emailService,
            IMapper mapper)
        {
            _appointmentRepository = appointmentRepository;
            _patientRepository = patientRepository;
            _doctorRepository = doctorRepository;
            _googleCalendarService = googleCalendarService;
            _emailService = emailService;
            _mapper = mapper;
        }

        public async Task<AppointmentDto> Execute(AppointmentAddDto appointmentAddDto, CancellationToken cancellationToken)
        {
            // Validate patient exists
            var patient = await _patientRepository.GetByIdAsync(appointmentAddDto.PatientId, cancellationToken);
            if (patient == null)
            {
                throw new ValidationException("Patient not found.");
            }

            // Validate doctor exists
            var doctor = await _doctorRepository.GetByIdAsync(appointmentAddDto.DoctorId, cancellationToken);
            if (doctor == null)
            {
                throw new ValidationException("Doctor not found.");
            }

            var appointment = _mapper.Map<Appointment>(appointmentAddDto) ?? throw new ReverseMapException("Failed to map Appointment.");

            var appointmentAggregate = new AppointmentAggr(appointment);
            appointmentAggregate.StartValidation();

            // Check doctor availability and daily limits
            var appointmentDate = appointment.AppointmentDateTime.Date;
            var currentAppointmentCount = await _doctorRepository.GetDailyAppointmentCountAsync(doctor.DoctorId, appointmentDate, cancellationToken);
            appointmentAggregate.ValidateDoctorAvailability(doctor, currentAppointmentCount);

            // Check for scheduling conflicts
            var existingAppointments = await _appointmentRepository.GetByDoctorAndDateAsync(doctor.DoctorId, appointmentDate, cancellationToken);
            appointmentAggregate.ValidateTimeSlot(existingAppointments);

            appointmentAggregate.InitializeAdd();

            var appointmentResponse = await _appointmentRepository.AddAsync(appointment, cancellationToken);

            // Sync to Google Calendar if doctor is connected
            try
            {
                if (await _googleCalendarService.IsDoctorConnectedAsync(doctor.DoctorId, cancellationToken))
                {
                    var googleEventId = await _googleCalendarService.CreateAppointmentEventAsync(
                        doctor.DoctorId,
                        patient.FullName,
                        doctor.DisplayName,
                        appointmentResponse.AppointmentDateTime,
                        appointmentResponse.Duration,
                        appointmentResponse.Reason,
                        cancellationToken);

                    if (googleEventId != null)
                    {
                        appointmentResponse.GoogleEventId = googleEventId;
                        await _appointmentRepository.UpdateAsync(appointmentResponse, cancellationToken);
                    }
                }
            }
            catch
            {
                // Google Calendar sync failure should not block appointment creation
            }

            // Send email confirmation to the patient (non-blocking)
            try
            {
                if (_emailService.IsEnabled && !string.IsNullOrWhiteSpace(patient.Email))
                {
                    var sent = await _emailService.SendAppointmentConfirmationAsync(
                        patient.Email,
                        patient.FullName,
                        doctor.DisplayName,
                        appointmentResponse.AppointmentDateTime,
                        appointmentResponse.Reason,
                        cancellationToken);

                    if (sent)
                    {
                        appointmentResponse.ConfirmationSent = true;
                        await _appointmentRepository.UpdateAsync(appointmentResponse, cancellationToken);
                    }
                }
            }
            catch
            {
                // Email notification failure should not block appointment creation
            }

            return _mapper.Map<AppointmentDto>(appointmentResponse);
        }
    }
}
