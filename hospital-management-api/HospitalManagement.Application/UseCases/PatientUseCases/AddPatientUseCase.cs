using AutoMapper;
using HospitalManagement.Application.DTOs.Patients;
using HospitalManagement.Domain.Aggregates.PatientAggregates;
using HospitalManagement.Domain.Common.Exceptions;
using HospitalManagement.Domain.Entities;
using HospitalManagement.Domain.Interfaces.Repositories;

namespace HospitalManagement.Application.UseCases.PatientUseCases
{
    public class AddPatientUseCase
    {
        private readonly IPatientRepository _patientRepository;
        private readonly IMapper _mapper;

        public AddPatientUseCase(IPatientRepository patientRepository, IMapper mapper)
        {
            _patientRepository = patientRepository;
            _mapper = mapper;
        }

        public async Task<PatientDto> Execute(PatientAddDto patientAddDto, CancellationToken cancellationToken)
        {
            var patient = _mapper.Map<Patient>(patientAddDto) ?? throw new ReverseMapException("Failed to map Patient.");
            
            // Check email uniqueness if provided
            if (!string.IsNullOrEmpty(patient.Email))
            {
                var isEmailUnique = await _patientRepository.IsEmailUniqueAsync(patient.Email, null, cancellationToken);
                if (!isEmailUnique)
                {
                    throw new ValidationException("Email address is already in use by another patient.");
                }
            }

            var patientAggregate = new PatientAggr(patient);
            patientAggregate.StartValidation();
            patientAggregate.InitializeAdd();

            var patientResponse = await _patientRepository.AddAsync(patient, cancellationToken);
            return _mapper.Map<PatientDto>(patientResponse);
        }
    }
}
