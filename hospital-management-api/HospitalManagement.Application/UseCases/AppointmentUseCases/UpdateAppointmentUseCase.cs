using AutoMapper;
using HospitalManagement.Application.DTOs.Appointments;
using HospitalManagement.Domain.Aggregates.AppointmentAggregates;
using HospitalManagement.Domain.Common.Exceptions;
using HospitalManagement.Domain.Interfaces.Repositories;

namespace HospitalManagement.Application.UseCases.AppointmentUseCases
{
    public class UpdateAppointmentUseCase
    {
        private readonly IAppointmentRepository _appointmentRepository;
        private readonly IDoctorRepository _doctorRepository;
        private readonly IMapper _mapper;

        public UpdateAppointmentUseCase(
            IAppointmentRepository appointmentRepository,
            IDoctorRepository doctorRepository,
            IMapper mapper)
        {
            _appointmentRepository = appointmentRepository;
            _doctorRepository = doctorRepository;
            _mapper = mapper;
        }

        public async Task<AppointmentDto> Execute(int appointmentId, AppointmentUpdateDto appointmentUpdateDto, CancellationToken cancellationToken)
        {
            var existingAppointment = await _appointmentRepository.GetByIdAsync(appointmentId, cancellationToken);
            if (existingAppointment == null)
            {
                throw new ValidationException("Appointment not found.");
            }

            var appointmentAggregate = new AppointmentAggr(existingAppointment);

            // If status is being changed, validate the transition
            if (appointmentUpdateDto.Status != existingAppointment.Status)
            {
                appointmentAggregate.UpdateStatus(appointmentUpdateDto.Status);
            }

            // If time is being changed, validate conflicts
            if (appointmentUpdateDto.AppointmentDateTime != existingAppointment.AppointmentDateTime ||
                appointmentUpdateDto.Duration != existingAppointment.Duration)
            {
                _mapper.Map(appointmentUpdateDto, existingAppointment);
                appointmentAggregate.StartValidation();

                var appointmentDate = existingAppointment.AppointmentDateTime.Date;
                var existingAppointments = await _appointmentRepository.GetByDoctorAndDateAsync(
                    existingAppointment.DoctorId, appointmentDate, cancellationToken);
                
                appointmentAggregate.ValidateTimeSlot(existingAppointments);
            }
            else
            {
                _mapper.Map(appointmentUpdateDto, existingAppointment);
            }

            existingAppointment.UpdatedDate = DateTime.UtcNow;

            var appointmentResponse = await _appointmentRepository.UpdateAsync(existingAppointment, cancellationToken);
            return _mapper.Map<AppointmentDto>(appointmentResponse);
        }
    }
}
