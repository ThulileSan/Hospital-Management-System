using HospitalManagement.Domain.Entities;

namespace HospitalManagement.Domain.Interfaces.Repositories
{
    public interface IDoctorRepository : IRepository<Doctor>
    {
        Task<Doctor?> GetByLicenseNumberAsync(string licenseNumber, CancellationToken cancellationToken = default);
        Task<IEnumerable<Doctor>> GetByDepartmentAsync(int departmentId, CancellationToken cancellationToken = default);
        Task<IEnumerable<Doctor>> GetAvailableDoctorsAsync(CancellationToken cancellationToken = default);
        Task<bool> IsLicenseNumberUniqueAsync(string licenseNumber, int? excludeDoctorId = null, CancellationToken cancellationToken = default);
        Task<int> GetDailyAppointmentCountAsync(int doctorId, DateTime date, CancellationToken cancellationToken = default);
    }
}
