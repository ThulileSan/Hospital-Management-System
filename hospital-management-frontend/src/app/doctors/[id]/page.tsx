import { Suspense } from 'react';
import Link from 'next/link';
import { notFound } from 'next/navigation';
import { ArrowLeft, Phone, Mail, Clock, Building2, Stethoscope } from 'lucide-react';
import { getDoctorById, getDoctorMedicalRecords } from '@/lib/api';
import { GoogleCalendarButton } from '@/components/google-calendar-button';
import styles from '../doctors.module.scss';

interface Props {
  params: Promise<{ id: string }>;
}

export default async function DoctorDetailPage({ params }: Props) {
  const { id } = await params;
  const doctorId = Number(id);

  if (isNaN(doctorId)) notFound();

  const [doctorRes, recordsRes] = await Promise.allSettled([
    getDoctorById(doctorId),
    getDoctorMedicalRecords(doctorId),
  ]);

  if (doctorRes.status === 'rejected') notFound();

  const doctor = doctorRes.value;
  const records = recordsRes.status === 'fulfilled' ? recordsRes.value : [];

  const fmt = (val: string | null | undefined) => val || '—';
  const fmtDate = (d: string) => new Date(d).toLocaleDateString('en-GB', { day: '2-digit', month: 'short', year: 'numeric' });
  const fmtTime = (t: string) => {
    if (!t) return '—';
    const parts = t.split(':');
    return `${parts[0]}:${parts[1]}`;
  };

  return (
    <div>
      <Link href="/doctors" className={styles.backLink}>
        <ArrowLeft size={15} /> Back to Doctors
      </Link>

      <div className={styles.pageHeader}>
        <div>
          <h1>{doctor.displayName}</h1>
          <p>{doctor.specialization || 'General Practitioner'} · {doctor.departmentName}</p>
        </div>
        <div className={styles.badgeRow}>
          <span className={`${styles.badge} ${doctor.isAvailable ? styles.available : styles.unavailable}`}>
            {doctor.isAvailable ? 'Available' : 'Unavailable'}
          </span>
          <span className={`${styles.badge} ${doctor.isActive ? styles.active : styles.inactive}`}>
            {doctor.isActive ? 'Active' : 'Inactive'}
          </span>
        </div>
      </div>

      <Suspense fallback={null}>
        <GoogleCalendarButton doctorId={doctorId} />
      </Suspense>

      <div className={styles.profileGrid}>
        {/* Left column — doctor info */}
        <div>
          <div className={styles.card} style={{ marginBottom: '1.5rem' }}>
            <div className={styles.cardHeader}>Professional Details</div>
            <div className={styles.cardBody}>
              {[
                ['Full Name',      doctor.fullName],
                ['License Number', doctor.licenseNumber],
                ['Specialization', fmt(doctor.specialization)],
                ['Department',     doctor.departmentName],
                ['Hire Date',      fmtDate(doctor.hireDate)],
              ].map(([label, value]) => (
                <div key={label} className={styles.infoRow}>
                  <span className={styles.infoLabel}>{label}</span>
                  <span className={styles.infoValue}>{value}</span>
                </div>
              ))}
            </div>
          </div>

          <div className={styles.card} style={{ marginBottom: '1.5rem' }}>
            <div className={styles.cardHeader}>Contact & Schedule</div>
            <div className={styles.cardBody}>
              {[
                ['Phone',       fmt(doctor.phone)],
                ['Email',       fmt(doctor.email)],
                ['Working Hours', `${fmtTime(doctor.workingHoursStart)} – ${fmtTime(doctor.workingHoursEnd)}`],
                ['Max Daily Appointments', String(doctor.maxDailyAppointments)],
              ].map(([label, value]) => (
                <div key={label} className={styles.infoRow}>
                  <span className={styles.infoLabel}>{label}</span>
                  <span className={styles.infoValue}>{value}</span>
                </div>
              ))}
            </div>
          </div>
        </div>

        {/* Right column — medical records */}
        <div className={styles.card}>
          <div className={styles.cardHeader}>
            <Stethoscope size={14} style={{ display: 'inline', marginRight: 6 }} />
            Medical Records ({records.length})
          </div>
          {records.length === 0 ? (
            <div className={styles.empty}>No medical records authored by this doctor.</div>
          ) : (
            <table>
              <thead>
                <tr style={{ background: '#f8fafc', borderBottom: '1px solid #e2e8f0' }}>
                  <th style={{ textAlign: 'left', padding: '12px 16px', fontSize: '0.75rem', fontWeight: 600, color: '#64748b', textTransform: 'uppercase' }}>Visit Date</th>
                  <th style={{ textAlign: 'left', padding: '12px 16px', fontSize: '0.75rem', fontWeight: 600, color: '#64748b', textTransform: 'uppercase' }}>Patient</th>
                  <th style={{ textAlign: 'left', padding: '12px 16px', fontSize: '0.75rem', fontWeight: 600, color: '#64748b', textTransform: 'uppercase' }}>Diagnosis</th>
                  <th style={{ textAlign: 'left', padding: '12px 16px', fontSize: '0.75rem', fontWeight: 600, color: '#64748b', textTransform: 'uppercase' }}>Rx</th>
                </tr>
              </thead>
              <tbody>
                {records.map((r) => (
                  <tr key={r.recordId} style={{ borderBottom: '1px solid #e2e8f0' }}>
                    <td style={{ padding: '12px 16px', fontSize: '0.875rem' }}>
                      <Link href={`/medical-records/${r.recordId}`} style={{ color: '#1e40af', fontWeight: 600, textDecoration: 'none' }}>
                        {fmtDate(r.visitDate)}
                      </Link>
                    </td>
                    <td style={{ padding: '12px 16px', fontSize: '0.875rem' }}>
                      <Link href={`/patients/${r.patientId}`} style={{ color: '#1e40af', fontWeight: 600, textDecoration: 'none' }}>
                        {r.patientName}
                      </Link>
                    </td>
                    <td style={{ padding: '12px 16px', fontSize: '0.875rem' }}>{r.diagnosis}</td>
                    <td style={{ padding: '12px 16px', fontSize: '0.875rem' }}>{r.prescriptionCount}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          )}
        </div>
      </div>
    </div>
  );
}
