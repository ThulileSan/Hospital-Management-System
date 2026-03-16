using AutoMapper;
using HospitalManagement.Application.DTOs.Departments;
using HospitalManagement.Domain.Common.Exceptions;
using HospitalManagement.Domain.Entities;
using HospitalManagement.Domain.Interfaces.Repositories;

namespace HospitalManagement.Application.UseCases.DepartmentUseCases
{
    public class AddDepartmentUseCase
    {
        private readonly IDepartmentRepository _departmentRepository;
        private readonly IMapper _mapper;

        public AddDepartmentUseCase(IDepartmentRepository departmentRepository, IMapper mapper)
        {
            _departmentRepository = departmentRepository;
            _mapper = mapper;
        }

        public async Task<DepartmentDto> Execute(DepartmentAddDto departmentAddDto, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(departmentAddDto.Name))
            {
                throw new ValidationException("Department name is required.");
            }

            var isUnique = await _departmentRepository.IsNameUniqueAsync(departmentAddDto.Name, null, cancellationToken);
            if (!isUnique)
            {
                throw new ValidationException("Department name must be unique.");
            }

            var department = _mapper.Map<Department>(departmentAddDto) ?? throw new ReverseMapException("Failed to map Department.");
            department.IsActive = true;
            department.CreatedDate = DateTime.UtcNow;

            var addedDepartment = await _departmentRepository.AddAsync(department, cancellationToken);
            return _mapper.Map<DepartmentDto>(addedDepartment);
        }
    }
}
