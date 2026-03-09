using AutoMapper;
using HospitalManagement.Application.DTOs.Patients;
using HospitalManagement.Domain.Aggregates.PatientAggregates;
using HospitalManagement.Domain.Common.Exceptions;
using HospitalManagement.Domain.Interfaces.Repositories;

namespace HospitalManagement.Application.UseCases.PatientUseCases
{
    public class UpdatePatientUseCase
    {
        private readonly IPatientRepository _patientRepository;
        private readonly IMapper _mapper;

        public UpdatePatientUseCase(IPatientRepository patientRepository, IMapper mapper)
        {
            _patientRepository = patientRepository;
            _mapper = mapper;
        }

        public async Task<PatientDto> Execute(int patientId, PatientUpdateDto patientUpdateDto, CancellationToken cancellationToken)
        {
            var existingPatient = await _patientRepository.GetByIdAsync(patientId, cancellationToken);
            if (existingPatient == null)
            {
                throw new ValidationException("Patient not found.");
            }

            // Check email uniqueness if provided and changed
            if (!string.IsNullOrEmpty(patientUpdateDto.Email) && patientUpdateDto.Email != existingPatient.Email)
            {
                var isEmailUnique = await _patientRepository.IsEmailUniqueAsync(patientUpdateDto.Email, patientId, cancellationToken);
                if (!isEmailUnique)
                {
                    throw new ValidationException("Email address is already in use by another patient.");
                }
            }

            _mapper.Map(patientUpdateDto, existingPatient);

            var patientAggregate = new PatientAggr(existingPatient);
            patientAggregate.StartValidation();
            patientAggregate.InitializeUpdate();

            var patientResponse = await _patientRepository.UpdateAsync(existingPatient, cancellationToken);
            return _mapper.Map<PatientDto>(patientResponse);
        }
    }
}
