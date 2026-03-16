using AutoMapper;
using HospitalManagement.Application.DTOs.Doctors;
using HospitalManagement.Domain.Interfaces.Repositories;

namespace HospitalManagement.Application.UseCases.DoctorUseCases
{
    public class GetDoctorsByDepartmentUseCase
    {
        private readonly IDoctorRepository _doctorRepository;
        private readonly IMapper _mapper;

        public GetDoctorsByDepartmentUseCase(IDoctorRepository doctorRepository, IMapper mapper)
        {
            _doctorRepository = doctorRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<DoctorDto>> Execute(int departmentId, CancellationToken cancellationToken)
        {
            var doctors = await _doctorRepository.GetByDepartmentAsync(departmentId, cancellationToken);
            return _mapper.Map<IEnumerable<DoctorDto>>(doctors);
        }
    }
}
