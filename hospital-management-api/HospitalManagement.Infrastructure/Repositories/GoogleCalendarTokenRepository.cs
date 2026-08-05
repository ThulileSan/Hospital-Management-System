using Microsoft.EntityFrameworkCore;
using HospitalManagement.Domain.Entities;
using HospitalManagement.Domain.Interfaces.Repositories;
using HospitalManagement.Infrastructure.Data;

namespace HospitalManagement.Infrastructure.Repositories
{
    public class GoogleCalendarTokenRepository : RepositoryBase<GoogleCalendarToken>, IGoogleCalendarTokenRepository
    {
        public GoogleCalendarTokenRepository(HospitalContext context) : base(context) { }

        public async Task<GoogleCalendarToken?> GetByDoctorIdAsync(int doctorId, CancellationToken cancellationToken = default)
        {
            return await _dbSet.FirstOrDefaultAsync(t => t.DoctorId == doctorId, cancellationToken);
        }

        public async Task<bool> ExistsForDoctorAsync(int doctorId, CancellationToken cancellationToken = default)
        {
            return await _dbSet.AnyAsync(t => t.DoctorId == doctorId, cancellationToken);
        }
    }
}
