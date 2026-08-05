using HospitalManagement.Application.Interfaces;
using HospitalManagement.Domain.Common;
using HospitalManagement.Domain.Common.Exceptions;
using HospitalManagement.Domain.Interfaces.Repositories;

namespace HospitalManagement.Application.UseCases.PatientUseCases
{
    public class GetPatientAiSummaryUseCase
    {
        private readonly IPatientRepository _patientRepository;
        private readonly IMedicalRecordRepository _medicalRecordRepository;
        private readonly IAiService _aiService;

        public GetPatientAiSummaryUseCase(
            IPatientRepository patientRepository,
            IMedicalRecordRepository medicalRecordRepository,
            IAiService aiService)
        {
            _patientRepository = patientRepository;
            _medicalRecordRepository = medicalRecordRepository;
            _aiService = aiService;
        }

        public async Task<string> Execute(int patientId, CancellationToken cancellationToken = default)
        {
            var patient = await _patientRepository.GetByIdAsync(patientId, cancellationToken);
            if (patient == null)
            {
                throw new ValidationException("Patient not found.");
            }

            if (!_aiService.IsEnabled)
            {
                return "AI summary is not enabled. Please configure the AI service.";
            }

            var records = await _medicalRecordRepository.GetByPatientAsync(patientId, cancellationToken);

            var recordSummaries = records.Select(r => new MedicalRecordSummary(
                r.VisitDate,
                r.Doctor?.DisplayName ?? "Unknown",
                r.Diagnosis,
                r.Treatment,
                r.Notes,
                r.Prescriptions.Select(p => new PrescriptionSummary(
                    p.MedicationName,
                    p.Dosage,
                    p.Frequency,
                    p.Duration,
                    p.IsActive))));

            var genderLabel = patient.Gender switch
            {
                Gender.Male => "Male",
                Gender.Female => "Female",
                _ => "Other"
            };

            var bloodTypeLabel = patient.BloodType?.ToString() ?? "Unknown";

            return await _aiService.GeneratePatientSummaryAsync(
                patient.FullName,
                patient.Age,
                genderLabel,
                bloodTypeLabel,
                patient.Allergies,
                recordSummaries,
                cancellationToken);
        }
    }
}
