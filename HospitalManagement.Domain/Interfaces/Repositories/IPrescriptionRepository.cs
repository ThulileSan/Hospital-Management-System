using HospitalManagement.Domain.Entities;

namespace HospitalManagement.Domain.Interfaces.Repositories
{
    public interface IPrescriptionRepository : IRepository<Prescription>
    {
        Task<IEnumerable<Prescription>> GetByMedicalRecordAsync(int medicalRecordId, CancellationToken cancellationToken = default);
        Task<IEnumerable<Prescription>> GetByPatientAsync(int patientId, CancellationToken cancellationToken = default);
        Task<IEnumerable<Prescription>> GetActivePrescriptionsAsync(int patientId, CancellationToken cancellationToken = default);
        Task<IEnumerable<Prescription>> GetExpiredPrescriptionsAsync(CancellationToken cancellationToken = default);
    }
}
