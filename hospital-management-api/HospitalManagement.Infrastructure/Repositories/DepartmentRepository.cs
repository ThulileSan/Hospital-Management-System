using Microsoft.EntityFrameworkCore;
using HospitalManagement.Domain.Entities;
using HospitalManagement.Domain.Interfaces.Repositories;
using HospitalManagement.Infrastructure.Data;

namespace HospitalManagement.Infrastructure.Repositories
{
    public class DepartmentRepository : RepositoryBase<Department>, IDepartmentRepository
    {
        public DepartmentRepository(HospitalContext context) : base(context) { }

        public async Task<IEnumerable<Department>> GetActiveDepartmentsAsync(CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Include(d => d.HeadDoctor)
                .Where(d => d.IsActive)
                .OrderBy(d => d.Name)
                .ToListAsync(cancellationToken);
        }

        public async Task<Department?> GetByNameAsync(string name, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Include(d => d.HeadDoctor)
                .Include(d => d.Doctors)
                .FirstOrDefaultAsync(d => d.Name == name, cancellationToken);
        }

        public async Task<bool> IsNameUniqueAsync(string name, int? excludeDepartmentId = null, CancellationToken cancellationToken = default)
        {
            var query = _dbSet.Where(d => d.Name == name);
            
            if (excludeDepartmentId.HasValue)
            {
                query = query.Where(d => d.DepartmentId != excludeDepartmentId.Value);
            }

            return !await query.AnyAsync(cancellationToken);
        }

        public override async Task<Department> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Include(d => d.HeadDoctor)
                .Include(d => d.Doctors)
                .FirstOrDefaultAsync(d => d.DepartmentId == id, cancellationToken);
        }

        public override async Task<IEnumerable<Department>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Include(d => d.HeadDoctor)
                .OrderBy(d => d.Name)
                .ToListAsync(cancellationToken);
        }
    }
}
