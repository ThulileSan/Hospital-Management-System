using Microsoft.AspNetCore.Mvc;
using HospitalManagement.Application.DTOs.MedicalRecords;
using HospitalManagement.Application.UseCases.MedicalRecordUseCases;

namespace HospitalManagementApi.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class MedicalRecordsController : ControllerBase
    {
        private readonly GetPatientMedicalRecordsUseCase _getPatientMedicalRecordsUseCase;
        private readonly GetDoctorMedicalRecordsUseCase _getDoctorMedicalRecordsUseCase;
        private readonly GetMedicalRecordByAppointmentUseCase _getMedicalRecordByAppointmentUseCase;
        private readonly GetMedicalRecordByIdUseCase _getMedicalRecordByIdUseCase;
        private readonly AddMedicalRecordUseCase _addMedicalRecordUseCase;

        public MedicalRecordsController(
            GetPatientMedicalRecordsUseCase getPatientMedicalRecordsUseCase,
            GetDoctorMedicalRecordsUseCase getDoctorMedicalRecordsUseCase,
            GetMedicalRecordByAppointmentUseCase getMedicalRecordByAppointmentUseCase,
            GetMedicalRecordByIdUseCase getMedicalRecordByIdUseCase,
            AddMedicalRecordUseCase addMedicalRecordUseCase)
        {
            _getPatientMedicalRecordsUseCase = getPatientMedicalRecordsUseCase;
            _getDoctorMedicalRecordsUseCase = getDoctorMedicalRecordsUseCase;
            _getMedicalRecordByAppointmentUseCase = getMedicalRecordByAppointmentUseCase;
            _getMedicalRecordByIdUseCase = getMedicalRecordByIdUseCase;
            _addMedicalRecordUseCase = addMedicalRecordUseCase;
        }

        [HttpGet("patient/{patientId}")]
        [ProducesResponseType(typeof(List<MedicalRecordDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetPatientMedicalRecords(int patientId, CancellationToken cancellationToken = default)
        {
            var records = await _getPatientMedicalRecordsUseCase.Execute(patientId, cancellationToken);
            return Ok(records);
        }

        [HttpGet("doctor/{doctorId}")]
        [ProducesResponseType(typeof(List<MedicalRecordDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetDoctorMedicalRecords(int doctorId, CancellationToken cancellationToken = default)
        {
            var records = await _getDoctorMedicalRecordsUseCase.Execute(doctorId, cancellationToken);
            return Ok(records);
        }

        [HttpGet("appointment/{appointmentId}")]
        [ProducesResponseType(typeof(MedicalRecordDto), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetMedicalRecordByAppointment(int appointmentId, CancellationToken cancellationToken = default)
        {
            var record = await _getMedicalRecordByAppointmentUseCase.Execute(appointmentId, cancellationToken);
            return Ok(record);
        }

        [HttpGet("{recordId}")]
        [ProducesResponseType(typeof(MedicalRecordDto), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetMedicalRecordById(int recordId, CancellationToken cancellationToken = default)
        {
            var record = await _getMedicalRecordByIdUseCase.Execute(recordId, cancellationToken);
            return Ok(record);
        }

        [HttpPost]
        [ProducesResponseType(typeof(MedicalRecordDto), StatusCodes.Status201Created)]
        public async Task<IActionResult> AddMedicalRecord([FromBody] MedicalRecordAddDto medicalRecordAddDto, CancellationToken cancellationToken = default)
        {
            var medicalRecord = await _addMedicalRecordUseCase.Execute(medicalRecordAddDto, cancellationToken);

            return CreatedAtAction(nameof(GetMedicalRecordById), new { recordId = medicalRecord.RecordId }, medicalRecord);
        }
    }
}
