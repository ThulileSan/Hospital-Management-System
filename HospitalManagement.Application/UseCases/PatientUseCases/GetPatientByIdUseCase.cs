using AutoMapper;
using HospitalManagement.Application.DTOs.Patients;
using HospitalManagement.Domain.Common.Exceptions;
using HospitalManagement.Domain.Interfaces.Repositories;

namespace HospitalManagement.Application.UseCases.PatientUseCases
{
    public class GetPatientByIdUseCase
    {
        private readonly IPatientRepository _patientRepository;
        private readonly IMapper _mapper;

        public GetPatientByIdUseCase(IPatientRepository patientRepository, IMapper mapper)
        {
            _patientRepository = patientRepository;
            _mapper = mapper;
        }

        public async Task<PatientDto> Execute(int patientId, CancellationToken cancellationToken)
        {
            var patient = await _patientRepository.GetByIdAsync(patientId, cancellationToken);
            if (patient == null)
            {
                throw new ValidationException("Patient not found.");
            }

            return _mapper.Map<PatientDto>(patient);
        }
    }
}
