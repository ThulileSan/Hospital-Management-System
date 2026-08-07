using HospitalManagement.Application.DTOs.Ai;
using HospitalManagement.Application.Interfaces;
using HospitalManagement.Domain.Common;
using HospitalManagement.Domain.Common.Exceptions;
using HospitalManagement.Domain.Interfaces.Repositories;

namespace HospitalManagement.Application.UseCases.PatientUseCases
{
    public class CheckDrugInteractionsUseCase
    {
        private readonly IPatientRepository _patientRepository;
        private readonly IPrescriptionRepository _prescriptionRepository;
        private readonly IMedicalRecordRepository _medicalRecordRepository;
        private readonly IAiService _aiService;

        public CheckDrugInteractionsUseCase(
            IPatientRepository patientRepository,
            IPrescriptionRepository prescriptionRepository,
            IMedicalRecordRepository medicalRecordRepository,
            IAiService aiService)
        {
            _patientRepository = patientRepository;
            _prescriptionRepository = prescriptionRepository;
            _medicalRecordRepository = medicalRecordRepository;
            _aiService = aiService;
        }

        public async Task<DrugInteractionResultDto> Execute(
            int patientId,
            DrugInteractionCheckDto request,
            CancellationToken cancellationToken = default)
        {
            var patient = await _patientRepository.GetByIdAsync(patientId, cancellationToken);
            if (patient == null)
            {
                throw new NotFoundException("Patient not found.");
            }

            var proposedMedications = (request.ProposedMedications ?? new List<string>())
                .Where(m => !string.IsNullOrWhiteSpace(m))
                .Select(m => m.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (proposedMedications.Count == 0)
            {
                throw new ValidationException("At least one proposed medication is required.");
            }

            var activePrescriptions = await _prescriptionRepository.GetActivePrescriptionsAsync(patientId, cancellationToken);
            var existingMedications = activePrescriptions
                .Select(p => string.IsNullOrWhiteSpace(p.Dosage)
                    ? p.MedicationName
                    : $"{p.MedicationName} ({p.Dosage}, {p.Frequency})")
                .ToList();

            var records = await _medicalRecordRepository.GetByPatientAsync(patientId, cancellationToken);
            var activeConditions = string.Join("; ", records
                .Where(r => !string.IsNullOrWhiteSpace(r.Diagnosis))
                .OrderByDescending(r => r.VisitDate)
                .Take(5)
                .Select(r => r.Diagnosis));

            var genderLabel = patient.Gender switch
            {
                Gender.Male => "Male",
                Gender.Female => "Female",
                _ => "Other"
            };

            var result = await _aiService.CheckDrugInteractionsAsync(
                patient.Age,
                genderLabel,
                patient.Allergies,
                existingMedications,
                proposedMedications,
                string.IsNullOrWhiteSpace(activeConditions) ? null : activeConditions,
                cancellationToken);

            return new DrugInteractionResultDto
            {
                OverallRisk = result.OverallRisk,
                Summary = result.Summary,
                Success = result.Success,
                Error = result.Error,
                ProposedMedications = proposedMedications,
                ExistingMedications = existingMedications,
                Warnings = result.Warnings.Select(w => new InteractionWarningDto
                {
                    Severity = w.Severity,
                    Type = w.Type,
                    MedicationsInvolved = w.MedicationsInvolved.ToList(),
                    Description = w.Description,
                    Recommendation = w.Recommendation
                }).ToList()
            };
        }
    }
}
