using AutoMapper;
using HospitalManagement.Application.DTOs.MedicalRecords;
using HospitalManagement.Domain.Interfaces.Repositories;

namespace HospitalManagement.Application.UseCases.MedicalRecordUseCases
{
    public class GetDoctorMedicalRecordsUseCase
    {
        private readonly IMedicalRecordRepository _medicalRecordRepository;
        private readonly IMapper _mapper;

        public GetDoctorMedicalRecordsUseCase(IMedicalRecordRepository medicalRecordRepository, IMapper mapper)
        {
            _medicalRecordRepository = medicalRecordRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<MedicalRecordDto>> Execute(int doctorId, CancellationToken cancellationToken)
        {
            var records = await _medicalRecordRepository.GetByDoctorAsync(doctorId, cancellationToken);
            return _mapper.Map<IEnumerable<MedicalRecordDto>>(records);
        }
    }
}
