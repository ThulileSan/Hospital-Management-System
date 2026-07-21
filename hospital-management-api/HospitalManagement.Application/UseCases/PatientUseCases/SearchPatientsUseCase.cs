using AutoMapper;
using HospitalManagement.Application.DTOs.Patients;
using HospitalManagement.Domain.Interfaces.Repositories;

namespace HospitalManagement.Application.UseCases.PatientUseCases
{
    public class SearchPatientsUseCase
    {
        private readonly IPatientRepository _patientRepository;
        private readonly IMapper _mapper;

        public SearchPatientsUseCase(IPatientRepository patientRepository, IMapper mapper)
        {
            _patientRepository = patientRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<PatientDto>> Execute(PatientSearchDto searchDto, CancellationToken cancellationToken)
        {
            IEnumerable<Domain.Entities.Patient> patients;

            if (!string.IsNullOrEmpty(searchDto.SearchTerm))
            {
                patients = await _patientRepository.SearchPatientsAsync(searchDto.SearchTerm, cancellationToken);
            }
            else
            {
                patients = await _patientRepository.GetAllAsync(cancellationToken);
            }

            return _mapper.Map<IEnumerable<PatientDto>>(patients);
        }
    }
}
