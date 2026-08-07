using Microsoft.AspNetCore.Mvc;
using HospitalManagement.Application.UseCases.PatientUseCases;
using HospitalManagement.Application.DTOs.Patients;
using HospitalManagement.Application.DTOs.Ai;

namespace HospitalManagementApi.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class PatientsController : ControllerBase
    {
        private readonly AddPatientUseCase _addPatientUseCase;
        private readonly UpdatePatientUseCase _updatePatientUseCase;
        private readonly GetPatientByIdUseCase _getPatientByIdUseCase;
        private readonly SearchPatientsUseCase _searchPatientsUseCase;
        private readonly GetPatientAiSummaryUseCase _getPatientAiSummaryUseCase;
        private readonly CheckDrugInteractionsUseCase _checkDrugInteractionsUseCase;

        public PatientsController(
            AddPatientUseCase addPatientUseCase,
            UpdatePatientUseCase updatePatientUseCase,
            GetPatientByIdUseCase getPatientByIdUseCase,
            SearchPatientsUseCase searchPatientsUseCase,
            GetPatientAiSummaryUseCase getPatientAiSummaryUseCase,
            CheckDrugInteractionsUseCase checkDrugInteractionsUseCase)
        {
            _addPatientUseCase = addPatientUseCase;
            _updatePatientUseCase = updatePatientUseCase;
            _getPatientByIdUseCase = getPatientByIdUseCase;
            _searchPatientsUseCase = searchPatientsUseCase;
            _getPatientAiSummaryUseCase = getPatientAiSummaryUseCase;
            _checkDrugInteractionsUseCase = checkDrugInteractionsUseCase;
        }

        [HttpPost]
        [ProducesResponseType(typeof(PatientDto), StatusCodes.Status200OK)]
        public async Task<IActionResult> AddPatient([FromBody] PatientAddDto patientAddDto,
            CancellationToken cancellationToken = default)
        {
            var patientResult = await _addPatientUseCase.Execute(patientAddDto, cancellationToken);
            return Ok(new { message = "Patient successfully registered.", data = patientResult });
        }

        [HttpPut("{patientId}")]
        [ProducesResponseType(typeof(PatientDto), StatusCodes.Status200OK)]
        public async Task<IActionResult> UpdatePatient(int patientId, [FromBody] PatientUpdateDto patientUpdateDto,
            CancellationToken cancellationToken = default)
        {
            var patientResult = await _updatePatientUseCase.Execute(patientId, patientUpdateDto, cancellationToken);
            return Ok(new { message = "Patient successfully updated.", data = patientResult });
        }

        [HttpGet("{patientId}")]
        [ProducesResponseType(typeof(PatientDto), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetPatientById(int patientId,
            CancellationToken cancellationToken = default)
        {
            var patientResult = await _getPatientByIdUseCase.Execute(patientId, cancellationToken);
            return Ok(patientResult);
        }

        [HttpGet("Search")]
        [ProducesResponseType(typeof(List<PatientDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> SearchPatients([FromQuery] PatientSearchDto searchDto,
            CancellationToken cancellationToken = default)
        {
            var patientsResult = await _searchPatientsUseCase.Execute(searchDto, cancellationToken);
            return Ok(patientsResult);
        }

        [HttpGet("{patientId}/ai-summary")]
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetPatientAiSummary(int patientId,
            CancellationToken cancellationToken = default)
        {
            var summary = await _getPatientAiSummaryUseCase.Execute(patientId, cancellationToken);
            return Ok(new { summary });
        }

        [HttpPost("{patientId}/check-interactions")]
        [ProducesResponseType(typeof(DrugInteractionResultDto), StatusCodes.Status200OK)]
        public async Task<IActionResult> CheckDrugInteractions(int patientId,
            [FromBody] DrugInteractionCheckDto request,
            CancellationToken cancellationToken = default)
        {
            var result = await _checkDrugInteractionsUseCase.Execute(patientId, request, cancellationToken);
            return Ok(result);
        }
    }
}
