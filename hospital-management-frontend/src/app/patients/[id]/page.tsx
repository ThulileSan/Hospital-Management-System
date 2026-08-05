import Link from 'next/link';
import { notFound } from 'next/navigation';
import { ArrowLeft, FileText, Pencil } from 'lucide-react';
import { getPatientById, getPatientMedicalRecords } from '@/lib/api';
import { GenderLabel, BloodTypeLabel } from '@/types';
import AiSummaryCard from '@/components/ai-summary-card';
import styles from '../patients.module.scss';

interface Props {
  params: Promise<{ id: string }>;
}

export default async function PatientDetailPage({ params }: Props) {
  const { id } = await params;
  const patientId = Number(id);

  if (isNaN(patientId)) notFound();

  const [patientRes, recordsRes] = await Promise.allSettled([
    getPatientById(patientId),
    getPatientMedicalRecords(patientId),
  ]);

  if (patientRes.status === 'rejected') notFound();

  const patient = patientRes.value;
  const records = recordsRes.status === 'fulfilled' ? recordsRes.value : [];

  const fmt = (val: string | null | undefined) => val || '—';
  const fmtDate = (d: string) => new Date(d).toLocaleDateString('en-GB', { day: '2-digit', month: 'short', year: 'numeric' });

  return (
    <div>
      <Link href="/patients" className={styles.backLink}>
        <ArrowLeft size={15} /> Back to Patients
      </Link>

      <div className={styles.pageHeader}>
        <div>
          <h1>{patient.fullName}</h1>
          <p>Patient ID: {patient.uniqueId} · Registered {fmtDate(patient.registrationDate)}</p>
        </div>
        <div style={{ display: 'flex', alignItems: 'center', gap: '12px' }}>
          <span className={`${styles.badge} ${patient.isActive ? styles.active : styles.inactive}`}>
            {patient.isActive ? 'Active' : 'Inactive'}
          </span>
          <Link href={`/patients/${patient.patientId}/edit`} className={styles.addBtn}>
            <Pencil size={14} /> Edit
          </Link>
        </div>
      </div>

      <div className={styles.profileGrid}>
        {/* Left column — patient info */}
        <div>
          <div className={styles.card} style={{ marginBottom: '1.5rem' }}>
            <div className={styles.cardHeader}>Personal Details</div>
            <div className={styles.cardBody}>
              {[
                ['Full Name',    patient.fullName],
                ['Date of Birth', fmtDate(patient.dateOfBirth)],
                ['Age',          `${patient.age} years`],
                ['Gender',       GenderLabel[patient.gender]],
                ['Blood Type',   patient.bloodType != null ? BloodTypeLabel[patient.bloodType] : '—'],
                ['Allergies',    fmt(patient.allergies)],
              ].map(([label, value]) => (
                <div key={label} className={styles.infoRow}>
                  <span className={styles.infoLabel}>{label}</span>
                  <span className={styles.infoValue}>{value}</span>
                </div>
              ))}
            </div>
          </div>

          <div className={styles.card} style={{ marginBottom: '1.5rem' }}>
            <div className={styles.cardHeader}>Contact Information</div>
            <div className={styles.cardBody}>
              {[
                ['Phone',   fmt(patient.phone)],
                ['Email',   fmt(patient.email)],
                ['Address', fmt(patient.address)],
              ].map(([label, value]) => (
                <div key={label} className={styles.infoRow}>
                  <span className={styles.infoLabel}>{label}</span>
                  <span className={styles.infoValue}>{value}</span>
                </div>
              ))}
            </div>
          </div>

          {(patient.emergencyContactName || patient.guardianName) && (
            <div className={styles.card}>
              <div className={styles.cardHeader}>
                {patient.requiresGuardian ? 'Guardian Details' : 'Emergency Contact'}
              </div>
              <div className={styles.cardBody}>
                {patient.requiresGuardian ? (
                  <>
                    {[
                      ['Guardian Name',         fmt(patient.guardianName)],
                      ['Guardian Phone',        fmt(patient.guardianPhone)],
                      ['Relationship',          fmt(patient.guardianRelationship)],
                    ].map(([label, value]) => (
                      <div key={label} className={styles.infoRow}>
                        <span className={styles.infoLabel}>{label}</span>
                        <span className={styles.infoValue}>{value}</span>
                      </div>
                    ))}
                  </>
                ) : (
                  <>
                    {[
                      ['Contact Name',   fmt(patient.emergencyContactName)],
                      ['Contact Phone',  fmt(patient.emergencyContactPhone)],
                      ['Relationship',   fmt(patient.emergencyContactRelationship)],
                    ].map(([label, value]) => (
                      <div key={label} className={styles.infoRow}>
                        <span className={styles.infoLabel}>{label}</span>
                        <span className={styles.infoValue}>{value}</span>
                      </div>
                    ))}
                  </>
                )}
              </div>
            </div>
          )}
        </div>

        {/* Right column — AI summary + medical records */}
        <div>
          <AiSummaryCard patientId={patient.patientId} />

          <div className={styles.card}>
          <div className={styles.cardHeader}>
            <FileText size={14} style={{ display: 'inline', marginRight: 6 }} />
            Medical Records ({records.length})
          </div>
          {records.length === 0 ? (
            <div className={styles.empty}>No medical records on file.</div>
          ) : (
            <table className={styles.table}>
              <thead>
                <tr>
                  <th>Visit Date</th>
                  <th>Doctor</th>
                  <th>Diagnosis</th>
                  <th>Prescriptions</th>
                </tr>
              </thead>
              <tbody>
                {records.map((r) => (
                  <tr key={r.recordId}>
                    <td>
                      <Link href={`/medical-records/${r.recordId}`} className={styles.nameCell}>
                        {fmtDate(r.visitDate)}
                      </Link>
                    </td>
                    <td>{r.doctorName}</td>
                    <td>{r.diagnosis}</td>
                    <td>{r.prescriptionCount}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          )}
          </div>
        </div>
      </div>
    </div>
  );
}
