using AutoMapper;
using HospitalManagement.Application.DTOs.Doctors;
using HospitalManagement.Domain.Common.Exceptions;
using HospitalManagement.Domain.Interfaces.Repositories;

namespace HospitalManagement.Application.UseCases.DoctorUseCases
{
    public class GetDoctorByIdUseCase
    {
        private readonly IDoctorRepository _doctorRepository;
        private readonly IMapper _mapper;

        public GetDoctorByIdUseCase(IDoctorRepository doctorRepository, IMapper mapper)
        {
            _doctorRepository = doctorRepository;
            _mapper = mapper;
        }

        public async Task<DoctorDto> Execute(int doctorId, CancellationToken cancellationToken)
        {
            var doctor = await _doctorRepository.GetByIdAsync(doctorId, cancellationToken);
            if (doctor == null)
            {
                throw new NotFoundException("Doctor not found.");
            }

            return _mapper.Map<DoctorDto>(doctor);
        }
    }
}
