using Microsoft.AspNetCore.Mvc;
using HospitalManagement.Application.DTOs.Doctors;
using HospitalManagement.Application.UseCases.DoctorUseCases;

namespace HospitalManagementApi.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class DoctorsController : ControllerBase
    {
        private readonly GetAllDoctorsUseCase _getAllDoctorsUseCase;
        private readonly GetDoctorByIdUseCase _getDoctorByIdUseCase;
        private readonly GetDoctorsByDepartmentUseCase _getDoctorsByDepartmentUseCase;
        private readonly GetAvailableDoctorsUseCase _getAvailableDoctorsUseCase;
        private readonly AddDoctorUseCase _addDoctorUseCase;

        public DoctorsController(
            GetAllDoctorsUseCase getAllDoctorsUseCase,
            GetDoctorByIdUseCase getDoctorByIdUseCase,
            GetDoctorsByDepartmentUseCase getDoctorsByDepartmentUseCase,
            GetAvailableDoctorsUseCase getAvailableDoctorsUseCase,
            AddDoctorUseCase addDoctorUseCase)
        {
            _getAllDoctorsUseCase = getAllDoctorsUseCase;
            _getDoctorByIdUseCase = getDoctorByIdUseCase;
            _getDoctorsByDepartmentUseCase = getDoctorsByDepartmentUseCase;
            _getAvailableDoctorsUseCase = getAvailableDoctorsUseCase;
            _addDoctorUseCase = addDoctorUseCase;
        }

        [HttpGet]
        [ProducesResponseType(typeof(List<DoctorDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllDoctors(CancellationToken cancellationToken = default)
        {
            var doctors = await _getAllDoctorsUseCase.Execute(cancellationToken);
            return Ok(doctors);
        }

        [HttpGet("{doctorId}")]
        [ProducesResponseType(typeof(DoctorDto), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetDoctorById(int doctorId, CancellationToken cancellationToken = default)
        {
            var doctor = await _getDoctorByIdUseCase.Execute(doctorId, cancellationToken);
            return Ok(doctor);
        }

        [HttpGet("department/{departmentId}")]
        [ProducesResponseType(typeof(List<DoctorDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetDoctorsByDepartment(int departmentId, CancellationToken cancellationToken = default)
        {
            var doctors = await _getDoctorsByDepartmentUseCase.Execute(departmentId, cancellationToken);
            return Ok(doctors);
        }

        [HttpGet("available")]
        [ProducesResponseType(typeof(List<DoctorDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAvailableDoctors(CancellationToken cancellationToken = default)
        {
            var doctors = await _getAvailableDoctorsUseCase.Execute(cancellationToken);
            return Ok(doctors);
        }

        [HttpPost]
        [ProducesResponseType(typeof(DoctorDto), StatusCodes.Status201Created)]
        public async Task<IActionResult> AddDoctor([FromBody] DoctorAddDto doctorAddDto, CancellationToken cancellationToken = default)
        {
            var doctor = await _addDoctorUseCase.Execute(doctorAddDto, cancellationToken);

            return CreatedAtAction(nameof(GetDoctorById), new { doctorId = doctor.DoctorId }, doctor);
        }
    }
}
