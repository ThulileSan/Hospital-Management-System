using AutoMapper;
using HospitalManagement.Application.DTOs.Doctors;
using HospitalManagement.Domain.Interfaces.Repositories;

namespace HospitalManagement.Application.UseCases.DoctorUseCases
{
    public class GetAllDoctorsUseCase
    {
        private readonly IDoctorRepository _doctorRepository;
        private readonly IMapper _mapper;

        public GetAllDoctorsUseCase(IDoctorRepository doctorRepository, IMapper mapper)
        {
            _doctorRepository = doctorRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<DoctorDto>> Execute(CancellationToken cancellationToken)
        {
            var doctors = await _doctorRepository.GetAllAsync(cancellationToken);
            return _mapper.Map<IEnumerable<DoctorDto>>(doctors);
        }
    }
}
