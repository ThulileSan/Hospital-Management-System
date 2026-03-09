using Microsoft.AspNetCore.Mvc;
using HospitalManagement.Application.DTOs.Doctors;
using HospitalManagement.Domain.Interfaces.Repositories;

namespace HospitalManagementApi.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class DoctorsController : ControllerBase
    {
        private readonly IDoctorRepository _doctorRepository;

        public DoctorsController(IDoctorRepository doctorRepository)
        {
            _doctorRepository = doctorRepository;
        }

        [HttpGet]
        [ProducesResponseType(typeof(List<DoctorDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllDoctors(CancellationToken cancellationToken = default)
        {
            var doctors = await _doctorRepository.GetAllAsync(cancellationToken);
            return Ok(doctors);
        }

        [HttpGet("{doctorId}")]
        [ProducesResponseType(typeof(DoctorDto), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetDoctorById(int doctorId, CancellationToken cancellationToken = default)
        {
            var doctor = await _doctorRepository.GetByIdAsync(doctorId, cancellationToken);
            if (doctor == null)
                return NotFound($"Doctor with ID {doctorId} not found.");
            
            return Ok(doctor);
        }

        [HttpGet("department/{departmentId}")]
        [ProducesResponseType(typeof(List<DoctorDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetDoctorsByDepartment(int departmentId, CancellationToken cancellationToken = default)
        {
            var doctors = await _doctorRepository.GetByDepartmentAsync(departmentId, cancellationToken);
            return Ok(doctors);
        }

        [HttpGet("available")]
        [ProducesResponseType(typeof(List<DoctorDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAvailableDoctors(CancellationToken cancellationToken = default)
        {
            var doctors = await _doctorRepository.GetAvailableDoctorsAsync(cancellationToken);
            return Ok(doctors);
        }
    }
}
