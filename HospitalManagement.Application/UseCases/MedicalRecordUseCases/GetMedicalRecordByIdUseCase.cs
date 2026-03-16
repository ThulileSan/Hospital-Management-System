using AutoMapper;
using HospitalManagement.Application.DTOs.MedicalRecords;
using HospitalManagement.Domain.Common.Exceptions;
using HospitalManagement.Domain.Interfaces.Repositories;

namespace HospitalManagement.Application.UseCases.MedicalRecordUseCases
{
    public class GetMedicalRecordByIdUseCase
    {
        private readonly IMedicalRecordRepository _medicalRecordRepository;
        private readonly IMapper _mapper;

        public GetMedicalRecordByIdUseCase(IMedicalRecordRepository medicalRecordRepository, IMapper mapper)
        {
            _medicalRecordRepository = medicalRecordRepository;
            _mapper = mapper;
        }

        public async Task<MedicalRecordDto> Execute(int recordId, CancellationToken cancellationToken)
        {
            var record = await _medicalRecordRepository.GetByIdAsync(recordId, cancellationToken);
            if (record == null)
            {
                throw new NotFoundException("Medical record not found.");
            }

            return _mapper.Map<MedicalRecordDto>(record);
        }
    }
}
