using HospitalManagement.Domain.Entities;

namespace HospitalManagement.Domain.Interfaces.Repositories
{
    public interface IMedicalRecordRepository : IRepository<MedicalRecord>
    {
        Task<IEnumerable<MedicalRecord>> GetByPatientAsync(int patientId, CancellationToken cancellationToken = default);
        Task<IEnumerable<MedicalRecord>> GetByDoctorAsync(int doctorId, CancellationToken cancellationToken = default);
        Task<MedicalRecord?> GetByAppointmentAsync(int appointmentId, CancellationToken cancellationToken = default);
        Task<IEnumerable<MedicalRecord>> GetPatientHistoryAsync(int patientId, DateTime? fromDate = null, DateTime? toDate = null, CancellationToken cancellationToken = default);
    }
}
