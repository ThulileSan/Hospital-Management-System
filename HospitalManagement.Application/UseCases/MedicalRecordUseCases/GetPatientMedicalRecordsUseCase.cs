using AutoMapper;
using HospitalManagement.Application.DTOs.MedicalRecords;
using HospitalManagement.Domain.Interfaces.Repositories;

namespace HospitalManagement.Application.UseCases.MedicalRecordUseCases
{
    public class GetPatientMedicalRecordsUseCase
    {
        private readonly IMedicalRecordRepository _medicalRecordRepository;
        private readonly IMapper _mapper;

        public GetPatientMedicalRecordsUseCase(IMedicalRecordRepository medicalRecordRepository, IMapper mapper)
        {
            _medicalRecordRepository = medicalRecordRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<MedicalRecordDto>> Execute(int patientId, CancellationToken cancellationToken)
        {
            var records = await _medicalRecordRepository.GetByPatientAsync(patientId, cancellationToken);
            return _mapper.Map<IEnumerable<MedicalRecordDto>>(records);
        }
    }
}
