using Microsoft.AspNetCore.Mvc;
using HospitalManagement.Domain.Interfaces.Repositories;
using HospitalManagement.Domain.Entities;

namespace HospitalManagementApi.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class MedicalRecordsController : ControllerBase
    {
        private readonly IMedicalRecordRepository _medicalRecordRepository;

        public MedicalRecordsController(IMedicalRecordRepository medicalRecordRepository)
        {
            _medicalRecordRepository = medicalRecordRepository;
        }

        [HttpGet("patient/{patientId}")]
        [ProducesResponseType(typeof(List<MedicalRecord>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetPatientMedicalRecords(int patientId, CancellationToken cancellationToken = default)
        {
            var records = await _medicalRecordRepository.GetByPatientAsync(patientId, cancellationToken);
            return Ok(records);
        }

        [HttpGet("doctor/{doctorId}")]
        [ProducesResponseType(typeof(List<MedicalRecord>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetDoctorMedicalRecords(int doctorId, CancellationToken cancellationToken = default)
        {
            var records = await _medicalRecordRepository.GetByDoctorAsync(doctorId, cancellationToken);
            return Ok(records);
        }

        [HttpGet("appointment/{appointmentId}")]
        [ProducesResponseType(typeof(MedicalRecord), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetMedicalRecordByAppointment(int appointmentId, CancellationToken cancellationToken = default)
        {
            var record = await _medicalRecordRepository.GetByAppointmentAsync(appointmentId, cancellationToken);
            if (record == null)
                return NotFound($"Medical record for appointment {appointmentId} not found.");
            
            return Ok(record);
        }

        [HttpGet("{recordId}")]
        [ProducesResponseType(typeof(MedicalRecord), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetMedicalRecordById(int recordId, CancellationToken cancellationToken = default)
        {
            var record = await _medicalRecordRepository.GetByIdAsync(recordId, cancellationToken);
            if (record == null)
                return NotFound($"Medical record with ID {recordId} not found.");
            
            return Ok(record);
        }
    }
}
