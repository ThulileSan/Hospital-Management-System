using Microsoft.EntityFrameworkCore;
using HospitalManagement.Domain.Entities;
using HospitalManagement.Domain.Interfaces.Repositories;
using HospitalManagement.Infrastructure.Data;
using HospitalManagement.Domain.Common;

namespace HospitalManagement.Infrastructure.Repositories
{
    public class AppointmentRepository : RepositoryBase<Appointment>, IAppointmentRepository
    {
        public AppointmentRepository(HospitalContext context) : base(context) { }

        public async Task<IEnumerable<Appointment>> GetByPatientAsync(int patientId, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Include(a => a.Doctor)
                .ThenInclude(d => d.Department)
                .Include(a => a.Patient)
                .Where(a => a.PatientId == patientId)
                .OrderByDescending(a => a.AppointmentDateTime)
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<Appointment>> GetByDoctorAsync(int doctorId, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .ThenInclude(d => d.Department)
                .Where(a => a.DoctorId == doctorId)
                .OrderByDescending(a => a.AppointmentDateTime)
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<Appointment>> GetByDoctorAndDateAsync(int doctorId, DateTime date, CancellationToken cancellationToken = default)
        {
            var startOfDay = date.Date;
            var endOfDay = startOfDay.AddDays(1);

            return await _dbSet
                .Include(a => a.Patient)
                .Where(a => a.DoctorId == doctorId &&
                           a.AppointmentDateTime >= startOfDay &&
                           a.AppointmentDateTime < endOfDay)
                .OrderBy(a => a.AppointmentDateTime)
                .ToListAsync(cancellationToken);
        }

        public async Task<bool> HasConflictAsync(int doctorId, DateTime startTime, DateTime endTime, int? excludeAppointmentId = null, CancellationToken cancellationToken = default)
        {
            var query = _dbSet.Where(a => a.DoctorId == doctorId &&
                                          a.Status == AppointmentStatus.Scheduled &&
                                          ((a.AppointmentDateTime < endTime && a.AppointmentDateTime.AddMinutes(a.Duration) > startTime)));

            if (excludeAppointmentId.HasValue)
            {
                query = query.Where(a => a.AppointmentId != excludeAppointmentId.Value);
            }

            return await query.AnyAsync(cancellationToken);
        }

        public async Task<IEnumerable<Appointment>> GetUpcomingAppointmentsAsync(int doctorId, CancellationToken cancellationToken = default)
        {
            var now = DateTime.UtcNow;
            return await _dbSet
                .Include(a => a.Patient)
                .Where(a => a.DoctorId == doctorId &&
                           a.Status == AppointmentStatus.Scheduled &&
                           a.AppointmentDateTime > now)
                .OrderBy(a => a.AppointmentDateTime)
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<DateTime>> GetAvailableSlotsAsync(int doctorId, DateTime date, CancellationToken cancellationToken = default)
        {
            var doctor = await _context.Doctors.FindAsync(doctorId);
            if (doctor == null) return new List<DateTime>();

            var startOfDay = date.Date.Add(doctor.WorkingHoursStart);
            var endOfDay = date.Date.Add(doctor.WorkingHoursEnd);

            var existingAppointments = await GetByDoctorAndDateAsync(doctorId, date, cancellationToken);
            var bookedSlots = existingAppointments
                .Where(a => a.Status == AppointmentStatus.Scheduled)
                .Select(a => new { Start = a.AppointmentDateTime, End = a.AppointmentDateTime.AddMinutes(a.Duration) })
                .ToList();

            var availableSlots = new List<DateTime>();
            var currentSlot = startOfDay;

            while (currentSlot.AddMinutes(30) <= endOfDay) // 30-minute slots
            {
                var slotEnd = currentSlot.AddMinutes(30);
                var isAvailable = !bookedSlots.Any(b => 
                    (currentSlot < b.End && slotEnd > b.Start));

                if (isAvailable)
                {
                    availableSlots.Add(currentSlot);
                }

                currentSlot = currentSlot.AddMinutes(30);
            }

            return availableSlots;
        }

        public async Task<IEnumerable<Appointment>> GetByStatusAsync(AppointmentStatus status, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .ThenInclude(d => d.Department)
                .Where(a => a.Status == status)
                .OrderBy(a => a.AppointmentDateTime)
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<Appointment>> GetAppointmentsNeedingReminderAsync(DateTime windowStart, DateTime windowEnd, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .Where(a => a.Status == AppointmentStatus.Scheduled &&
                            !a.ReminderSent &&
                            a.AppointmentDateTime >= windowStart &&
                            a.AppointmentDateTime <= windowEnd)
                .OrderBy(a => a.AppointmentDateTime)
                .ToListAsync(cancellationToken);
        }

        public override async Task<Appointment> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .ThenInclude(d => d.Department)
                .FirstOrDefaultAsync(a => a.AppointmentId == id, cancellationToken);
        }
    }
}
