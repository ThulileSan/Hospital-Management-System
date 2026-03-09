using AutoMapper;
using HospitalManagement.Application.DTOs.Appointments;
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
        private readonly IMapper _mapper;

        public ScheduleAppointmentUseCase(
            IAppointmentRepository appointmentRepository,
            IPatientRepository patientRepository,
            IDoctorRepository doctorRepository,
            IMapper mapper)
        {
            _appointmentRepository = appointmentRepository;
            _patientRepository = patientRepository;
            _doctorRepository = doctorRepository;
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
            return _mapper.Map<AppointmentDto>(appointmentResponse);
        }
    }
}
