namespace HospitalManagement.Application.Interfaces
{
    public interface IAiService
    {
        bool IsEnabled { get; }

        Task<string> GeneratePatientSummaryAsync(
            string patientName,
            int age,
            string gender,
            string? bloodType,
            string? allergies,
            IEnumerable<MedicalRecordSummary> medicalRecords,
            CancellationToken cancellationToken = default);
    }

    public record MedicalRecordSummary(
        DateTime VisitDate,
        string DoctorName,
        string? Diagnosis,
        string? Treatment,
        string? Notes,
        IEnumerable<PrescriptionSummary> Prescriptions);

    public record PrescriptionSummary(
        string MedicationName,
        string Dosage,
        string Frequency,
        int DurationDays,
        bool IsActive);
}
