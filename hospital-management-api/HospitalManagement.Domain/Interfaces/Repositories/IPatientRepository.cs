using HospitalManagement.Domain.Entities;

namespace HospitalManagement.Domain.Interfaces.Repositories
{
    public interface IPatientRepository : IRepository<Patient>
    {
        Task<Patient?> GetByUniqueIdAsync(Guid uniqueId, CancellationToken cancellationToken = default);
        Task<Patient?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
        Task<IEnumerable<Patient>> SearchPatientsAsync(string searchTerm, CancellationToken cancellationToken = default);
        Task<bool> IsEmailUniqueAsync(string email, int? excludePatientId = null, CancellationToken cancellationToken = default);
        Task<IEnumerable<Patient>> GetPatientsByDoctorAsync(int doctorId, CancellationToken cancellationToken = default);
    }
}
