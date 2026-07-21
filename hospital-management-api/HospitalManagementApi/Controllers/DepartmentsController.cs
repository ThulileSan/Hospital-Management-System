using Microsoft.AspNetCore.Mvc;
using HospitalManagement.Application.DTOs.Departments;
using HospitalManagement.Application.UseCases.DepartmentUseCases;

namespace HospitalManagementApi.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class DepartmentsController : ControllerBase
    {
        private readonly GetAllDepartmentsUseCase _getAllDepartmentsUseCase;
        private readonly GetActiveDepartmentsUseCase _getActiveDepartmentsUseCase;
        private readonly GetDepartmentByIdUseCase _getDepartmentByIdUseCase;
        private readonly AddDepartmentUseCase _addDepartmentUseCase;

        public DepartmentsController(
            GetAllDepartmentsUseCase getAllDepartmentsUseCase,
            GetActiveDepartmentsUseCase getActiveDepartmentsUseCase,
            GetDepartmentByIdUseCase getDepartmentByIdUseCase,
            AddDepartmentUseCase addDepartmentUseCase)
        {
            _getAllDepartmentsUseCase = getAllDepartmentsUseCase;
            _getActiveDepartmentsUseCase = getActiveDepartmentsUseCase;
            _getDepartmentByIdUseCase = getDepartmentByIdUseCase;
            _addDepartmentUseCase = addDepartmentUseCase;
        }

        [HttpGet]
        [ProducesResponseType(typeof(List<DepartmentDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllDepartments(CancellationToken cancellationToken = default)
        {
            var departments = await _getAllDepartmentsUseCase.Execute(cancellationToken);
            return Ok(departments);
        }

        [HttpGet("active")]
        [ProducesResponseType(typeof(List<DepartmentDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetActiveDepartments(CancellationToken cancellationToken = default)
        {
            var departments = await _getActiveDepartmentsUseCase.Execute(cancellationToken);
            return Ok(departments);
        }

        [HttpGet("{departmentId}")]
        [ProducesResponseType(typeof(DepartmentDto), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetDepartmentById(int departmentId, CancellationToken cancellationToken = default)
        {
            var department = await _getDepartmentByIdUseCase.Execute(departmentId, cancellationToken);
            return Ok(department);
        }

        [HttpPost]
        [ProducesResponseType(typeof(DepartmentDto), StatusCodes.Status201Created)]
        public async Task<IActionResult> AddDepartment([FromBody] DepartmentAddDto departmentAddDto, CancellationToken cancellationToken = default)
        {
            var department = await _addDepartmentUseCase.Execute(departmentAddDto, cancellationToken);

            return CreatedAtAction(nameof(GetDepartmentById), new { departmentId = department.DepartmentId }, department);
        }
    }
}
