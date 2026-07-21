using Microsoft.EntityFrameworkCore;
using HospitalManagement.Domain.Entities;
using HospitalManagement.Domain.Interfaces.Repositories;
using HospitalManagement.Infrastructure.Data;

namespace HospitalManagement.Infrastructure.Repositories
{
    public class PatientRepository : RepositoryBase<Patient>, IPatientRepository
    {
        public PatientRepository(HospitalContext context) : base(context) { }

        public async Task<Patient?> GetByUniqueIdAsync(Guid uniqueId, CancellationToken cancellationToken = default)
        {
            return await _dbSet.FirstOrDefaultAsync(p => p.UniqueId == uniqueId, cancellationToken);
        }

        public async Task<Patient?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
        {
            return await _dbSet.FirstOrDefaultAsync(p => p.Email == email, cancellationToken);
        }

        public async Task<IEnumerable<Patient>> SearchPatientsAsync(string searchTerm, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Where(p => p.FirstName.Contains(searchTerm) ||
                           p.LastName.Contains(searchTerm) ||
                           (p.Phone != null && p.Phone.Contains(searchTerm)) ||
                           (p.Email != null && p.Email.Contains(searchTerm)))
                .OrderBy(p => p.LastName)
                .ThenBy(p => p.FirstName)
                .ToListAsync(cancellationToken);
        }

        public async Task<bool> IsEmailUniqueAsync(string email, int? excludePatientId = null, CancellationToken cancellationToken = default)
        {
            var query = _dbSet.Where(p => p.Email == email);
            
            if (excludePatientId.HasValue)
            {
                query = query.Where(p => p.PatientId != excludePatientId.Value);
            }

            return !await query.AnyAsync(cancellationToken);
        }

        public async Task<IEnumerable<Patient>> GetPatientsByDoctorAsync(int doctorId, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Where(p => p.Appointments.Any(a => a.DoctorId == doctorId))
                .Distinct()
                .OrderBy(p => p.LastName)
                .ThenBy(p => p.FirstName)
                .ToListAsync(cancellationToken);
        }
    }
}
