using Microsoft.EntityFrameworkCore;
using HospitalManagement.Domain.Entities;
using HospitalManagement.Domain.Interfaces.Repositories;
using HospitalManagement.Infrastructure.Data;
using HospitalManagement.Domain.Common;

namespace HospitalManagement.Infrastructure.Repositories
{
    public class DoctorRepository : RepositoryBase<Doctor>, IDoctorRepository
    {
        public DoctorRepository(HospitalContext context) : base(context) { }

        public async Task<Doctor?> GetByLicenseNumberAsync(string licenseNumber, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Include(d => d.Department)
                .FirstOrDefaultAsync(d => d.LicenseNumber == licenseNumber, cancellationToken);
        }

        public async Task<IEnumerable<Doctor>> GetByDepartmentAsync(int departmentId, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Include(d => d.Department)
                .Where(d => d.DepartmentId == departmentId && d.IsActive)
                .OrderBy(d => d.LastName)
                .ThenBy(d => d.FirstName)
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<Doctor>> GetAvailableDoctorsAsync(CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Include(d => d.Department)
                .Where(d => d.IsAvailable && d.IsActive)
                .OrderBy(d => d.LastName)
                .ThenBy(d => d.FirstName)
                .ToListAsync(cancellationToken);
        }

        public async Task<bool> IsLicenseNumberUniqueAsync(string licenseNumber, int? excludeDoctorId = null, CancellationToken cancellationToken = default)
        {
            var query = _dbSet.Where(d => d.LicenseNumber == licenseNumber);
            
            if (excludeDoctorId.HasValue)
            {
                query = query.Where(d => d.DoctorId != excludeDoctorId.Value);
            }

            return !await query.AnyAsync(cancellationToken);
        }

        public async Task<int> GetDailyAppointmentCountAsync(int doctorId, DateTime date, CancellationToken cancellationToken = default)
        {
            var startOfDay = date.Date;
            var endOfDay = startOfDay.AddDays(1);

            return await _context.Appointments
                .Where(a => a.DoctorId == doctorId &&
                           a.AppointmentDateTime >= startOfDay &&
                           a.AppointmentDateTime < endOfDay &&
                           a.Status == AppointmentStatus.Scheduled)
                .CountAsync(cancellationToken);
        }

        public override async Task<Doctor> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Include(d => d.Department)
                .FirstOrDefaultAsync(d => d.DoctorId == id, cancellationToken);
        }

        public override async Task<IEnumerable<Doctor>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Include(d => d.Department)
                .OrderBy(d => d.LastName)
                .ThenBy(d => d.FirstName)
                .ToListAsync(cancellationToken);
        }
    }
}
