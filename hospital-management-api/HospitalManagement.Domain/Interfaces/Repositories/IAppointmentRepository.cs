using HospitalManagement.Domain.Entities;
using HospitalManagement.Domain.Common;

namespace HospitalManagement.Domain.Interfaces.Repositories
{
    public interface IAppointmentRepository : IRepository<Appointment>
    {
        Task<IEnumerable<Appointment>> GetByPatientAsync(int patientId, CancellationToken cancellationToken = default);
        Task<IEnumerable<Appointment>> GetByDoctorAsync(int doctorId, CancellationToken cancellationToken = default);
        Task<IEnumerable<Appointment>> GetByDoctorAndDateAsync(int doctorId, DateTime date, CancellationToken cancellationToken = default);
        Task<bool> HasConflictAsync(int doctorId, DateTime startTime, DateTime endTime, int? excludeAppointmentId = null, CancellationToken cancellationToken = default);
        Task<IEnumerable<Appointment>> GetUpcomingAppointmentsAsync(int doctorId, CancellationToken cancellationToken = default);
        Task<IEnumerable<DateTime>> GetAvailableSlotsAsync(int doctorId, DateTime date, CancellationToken cancellationToken = default);
        Task<IEnumerable<Appointment>> GetByStatusAsync(AppointmentStatus status, CancellationToken cancellationToken = default);
        Task<IEnumerable<Appointment>> GetAppointmentsNeedingReminderAsync(DateTime windowStart, DateTime windowEnd, CancellationToken cancellationToken = default);
    }
}
