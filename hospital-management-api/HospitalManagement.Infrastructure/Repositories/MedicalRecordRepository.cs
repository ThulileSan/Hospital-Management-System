using Microsoft.EntityFrameworkCore;
using HospitalManagement.Domain.Entities;
using HospitalManagement.Domain.Interfaces.Repositories;
using HospitalManagement.Infrastructure.Data;

namespace HospitalManagement.Infrastructure.Repositories
{
    public class MedicalRecordRepository : RepositoryBase<MedicalRecord>, IMedicalRecordRepository
    {
        public MedicalRecordRepository(HospitalContext context) : base(context) { }

        public async Task<IEnumerable<MedicalRecord>> GetByPatientAsync(int patientId, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Include(mr => mr.Doctor)
                .ThenInclude(d => d.Department)
                .Include(mr => mr.Prescriptions)
                .Where(mr => mr.PatientId == patientId)
                .OrderByDescending(mr => mr.VisitDate)
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<MedicalRecord>> GetByDoctorAsync(int doctorId, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Include(mr => mr.Patient)
                .Include(mr => mr.Prescriptions)
                .Where(mr => mr.DoctorId == doctorId)
                .OrderByDescending(mr => mr.VisitDate)
                .ToListAsync(cancellationToken);
        }

        public async Task<MedicalRecord?> GetByAppointmentAsync(int appointmentId, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Include(mr => mr.Patient)
                .Include(mr => mr.Doctor)
                .ThenInclude(d => d.Department)
                .Include(mr => mr.Prescriptions)
                .FirstOrDefaultAsync(mr => mr.AppointmentId == appointmentId, cancellationToken);
        }

        public async Task<IEnumerable<MedicalRecord>> GetPatientHistoryAsync(int patientId, DateTime? fromDate = null, DateTime? toDate = null, CancellationToken cancellationToken = default)
        {
            var query = _dbSet
                .Include(mr => mr.Doctor)
                .ThenInclude(d => d.Department)
                .Include(mr => mr.Prescriptions)
                .Where(mr => mr.PatientId == patientId);

            if (fromDate.HasValue)
            {
                query = query.Where(mr => mr.VisitDate >= fromDate.Value);
            }

            if (toDate.HasValue)
            {
                query = query.Where(mr => mr.VisitDate <= toDate.Value);
            }

            return await query
                .OrderByDescending(mr => mr.VisitDate)
                .ToListAsync(cancellationToken);
        }

        public override async Task<MedicalRecord> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Include(mr => mr.Patient)
                .Include(mr => mr.Doctor)
                .ThenInclude(d => d.Department)
                .Include(mr => mr.Prescriptions)
                .FirstOrDefaultAsync(mr => mr.RecordId == id, cancellationToken);
        }
    }
}
