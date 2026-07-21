using AutoMapper;
using HospitalManagement.Application.DTOs.Departments;
using HospitalManagement.Domain.Common.Exceptions;
using HospitalManagement.Domain.Interfaces.Repositories;

namespace HospitalManagement.Application.UseCases.DepartmentUseCases
{
    public class GetDepartmentByIdUseCase
    {
        private readonly IDepartmentRepository _departmentRepository;
        private readonly IMapper _mapper;

        public GetDepartmentByIdUseCase(IDepartmentRepository departmentRepository, IMapper mapper)
        {
            _departmentRepository = departmentRepository;
            _mapper = mapper;
        }

        public async Task<DepartmentDto> Execute(int departmentId, CancellationToken cancellationToken)
        {
            var department = await _departmentRepository.GetByIdAsync(departmentId, cancellationToken);
            if (department == null)
            {
                throw new NotFoundException("Department not found.");
            }

            return _mapper.Map<DepartmentDto>(department);
        }
    }
}
