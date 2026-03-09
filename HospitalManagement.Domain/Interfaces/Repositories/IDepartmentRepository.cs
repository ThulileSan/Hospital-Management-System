using HospitalManagement.Domain.Entities;

namespace HospitalManagement.Domain.Interfaces.Repositories
{
    public interface IDepartmentRepository : IRepository<Department>
    {
        Task<IEnumerable<Department>> GetActiveDepartmentsAsync(CancellationToken cancellationToken = default);
        Task<Department?> GetByNameAsync(string name, CancellationToken cancellationToken = default);
        Task<bool> IsNameUniqueAsync(string name, int? excludeDepartmentId = null, CancellationToken cancellationToken = default);
    }
}
