using AutoMapper;
using HospitalManagement.Application.DTOs.Doctors;
using HospitalManagement.Domain.Aggregates.DoctorAggregates;
using HospitalManagement.Domain.Common.Exceptions;
using HospitalManagement.Domain.Entities;
using HospitalManagement.Domain.Interfaces.Repositories;

namespace HospitalManagement.Application.UseCases.DoctorUseCases
{
    public class AddDoctorUseCase
    {
        private readonly IDoctorRepository _doctorRepository;
        private readonly IMapper _mapper;

        public AddDoctorUseCase(IDoctorRepository doctorRepository, IMapper mapper)
        {
            _doctorRepository = doctorRepository;
            _mapper = mapper;
        }

        public async Task<DoctorDto> Execute(DoctorAddDto doctorAddDto, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(doctorAddDto.LicenseNumber))
            {
                throw new ValidationException("Doctor license number is required.");
            }

            var isLicenseUnique = await _doctorRepository.IsLicenseNumberUniqueAsync(doctorAddDto.LicenseNumber, null, cancellationToken);
            if (!isLicenseUnique)
            {
                throw new ValidationException("Doctor license number must be unique.");
            }

            var doctor = _mapper.Map<Doctor>(doctorAddDto) ?? throw new ReverseMapException("Failed to map Doctor.");

            var doctorAggregate = new DoctorAggr(doctor);
            doctorAggregate.StartValidation();
            doctorAggregate.InitializeAdd();

            var doctorResponse = await _doctorRepository.AddAsync(doctor, cancellationToken);
            return _mapper.Map<DoctorDto>(doctorResponse);
        }
    }
}
