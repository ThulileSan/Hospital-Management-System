using Microsoft.EntityFrameworkCore;
using HospitalManagement.Domain.Entities;
using HospitalManagement.Domain.Interfaces.Repositories;
using HospitalManagement.Infrastructure.Data;

namespace HospitalManagement.Infrastructure.Repositories
{
    public class PrescriptionRepository : RepositoryBase<Prescription>, IPrescriptionRepository
    {
        public PrescriptionRepository(HospitalContext context) : base(context) { }

        public async Task<IEnumerable<Prescription>> GetByMedicalRecordAsync(int medicalRecordId, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Include(p => p.MedicalRecord)
                .ThenInclude(mr => mr.Patient)
                .Where(p => p.MedicalRecordId == medicalRecordId)
                .OrderByDescending(p => p.PrescribedDate)
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<Prescription>> GetByPatientAsync(int patientId, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Include(p => p.MedicalRecord)
                .ThenInclude(mr => mr.Doctor)
                .Where(p => p.MedicalRecord.PatientId == patientId)
                .OrderByDescending(p => p.PrescribedDate)
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<Prescription>> GetActivePrescriptionsAsync(int patientId, CancellationToken cancellationToken = default)
        {
            var currentDate = DateTime.UtcNow;
            return await _dbSet
                .Include(p => p.MedicalRecord)
                .ThenInclude(mr => mr.Doctor)
                .Where(p => p.MedicalRecord.PatientId == patientId &&
                           p.IsActive &&
                           p.PrescribedDate.AddDays(p.Duration) > currentDate)
                .OrderByDescending(p => p.PrescribedDate)
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<Prescription>> GetExpiredPrescriptionsAsync(CancellationToken cancellationToken = default)
        {
            var currentDate = DateTime.UtcNow;
            return await _dbSet
                .Include(p => p.MedicalRecord)
                .ThenInclude(mr => mr.Patient)
                .Where(p => p.IsActive &&
                           p.PrescribedDate.AddDays(p.Duration) <= currentDate)
                .OrderBy(p => p.PrescribedDate.AddDays(p.Duration))
                .ToListAsync(cancellationToken);
        }
    }
}
