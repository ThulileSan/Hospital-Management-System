using AutoMapper;
using HospitalManagement.Application.DTOs.MedicalRecords;
using HospitalManagement.Domain.Common.Exceptions;
using HospitalManagement.Domain.Interfaces.Repositories;

namespace HospitalManagement.Application.UseCases.MedicalRecordUseCases
{
    public class GetMedicalRecordByAppointmentUseCase
    {
        private readonly IMedicalRecordRepository _medicalRecordRepository;
        private readonly IMapper _mapper;

        public GetMedicalRecordByAppointmentUseCase(IMedicalRecordRepository medicalRecordRepository, IMapper mapper)
        {
            _medicalRecordRepository = medicalRecordRepository;
            _mapper = mapper;
        }

        public async Task<MedicalRecordDto> Execute(int appointmentId, CancellationToken cancellationToken)
        {
            var record = await _medicalRecordRepository.GetByAppointmentAsync(appointmentId, cancellationToken);
            if (record == null)
            {
                throw new NotFoundException("Medical record for appointment not found.");
            }

            return _mapper.Map<MedicalRecordDto>(record);
        }
    }
}
