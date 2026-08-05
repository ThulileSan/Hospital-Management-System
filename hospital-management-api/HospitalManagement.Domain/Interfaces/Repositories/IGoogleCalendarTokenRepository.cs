using HospitalManagement.Domain.Entities;

namespace HospitalManagement.Domain.Interfaces.Repositories
{
    public interface IGoogleCalendarTokenRepository : IRepository<GoogleCalendarToken>
    {
        Task<GoogleCalendarToken?> GetByDoctorIdAsync(int doctorId, CancellationToken cancellationToken = default);
        Task<bool> ExistsForDoctorAsync(int doctorId, CancellationToken cancellationToken = default);
    }
}
