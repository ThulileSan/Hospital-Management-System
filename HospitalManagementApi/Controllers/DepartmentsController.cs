using Microsoft.AspNetCore.Mvc;
using HospitalManagement.Domain.Interfaces.Repositories;
using HospitalManagement.Domain.Entities;

namespace HospitalManagementApi.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class DepartmentsController : ControllerBase
    {
        private readonly IDepartmentRepository _departmentRepository;

        public DepartmentsController(IDepartmentRepository departmentRepository)
        {
            _departmentRepository = departmentRepository;
        }

        [HttpGet]
        [ProducesResponseType(typeof(List<Department>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllDepartments(CancellationToken cancellationToken = default)
        {
            var departments = await _departmentRepository.GetAllAsync(cancellationToken);
            return Ok(departments);
        }

        [HttpGet("active")]
        [ProducesResponseType(typeof(List<Department>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetActiveDepartments(CancellationToken cancellationToken = default)
        {
            var departments = await _departmentRepository.GetActiveDepartmentsAsync(cancellationToken);
            return Ok(departments);
        }

        [HttpGet("{departmentId}")]
        [ProducesResponseType(typeof(Department), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetDepartmentById(int departmentId, CancellationToken cancellationToken = default)
        {
            var department = await _departmentRepository.GetByIdAsync(departmentId, cancellationToken);
            if (department == null)
                return NotFound($"Department with ID {departmentId} not found.");
            
            return Ok(department);
        }
    }
}
