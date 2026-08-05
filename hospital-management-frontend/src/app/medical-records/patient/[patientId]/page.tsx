import Link from 'next/link';
import { notFound } from 'next/navigation';
import { ArrowLeft, FileText, Activity, Thermometer, Ruler, Weight, HeartPulse } from 'lucide-react';
import { getPatientById, getPatientMedicalRecords } from '@/lib/api';
import styles from '../../medical-records.module.scss';

interface Props {
  params: Promise<{ patientId: string }>;
}

export default async function PatientRecordsTimelinePage({ params }: Props) {
  const { patientId } = await params;
  const id = Number(patientId);

  if (isNaN(id)) notFound();

  const [patientRes, recordsRes] = await Promise.allSettled([
    getPatientById(id),
    getPatientMedicalRecords(id),
  ]);

  if (patientRes.status === 'rejected') notFound();

  const patient = patientRes.value;
  const records = recordsRes.status === 'fulfilled' ? recordsRes.value : [];

  const fmtDate = (d: string) => new Date(d).toLocaleDateString('en-GB', { day: '2-digit', month: 'short', year: 'numeric' });

  const vitals = [
    { label: 'Height',        value: (r: typeof records[0]) => r.height ? `${r.height} cm` : null,     icon: <Ruler size={12} /> },
    { label: 'Weight',        value: (r: typeof records[0]) => r.weight ? `${r.weight} kg` : null,     icon: <Weight size={12} /> },
    { label: 'Temperature',   value: (r: typeof records[0]) => r.temperature ? `${r.temperature}°C` : null, icon: <Thermometer size={12} /> },
    { label: 'Blood Pressure', value: (r: typeof records[0]) => r.bloodPressure || null,               icon: <Activity size={12} /> },
    { label: 'Heart Rate',    value: (r: typeof records[0]) => r.heartRate ? `${r.heartRate} bpm` : null, icon: <HeartPulse size={12} /> },
  ];

  return (
    <div>
      <Link href="/medical-records" className={styles.backLink}>
        <ArrowLeft size={15} /> Back to Medical Records
      </Link>

      <div className={styles.pageHeader}>
        <div>
          <h1>{patient.fullName}</h1>
          <p>Medical record timeline · {records.length} {records.length === 1 ? 'record' : 'records'}</p>
        </div>
      </div>

      {records.length === 0 ? (
        <div className={styles.empty}>No medical records on file for this patient.</div>
      ) : (
        <div className={styles.timeline}>
          {records.map((record) => (
            <Link key={record.recordId} href={`/medical-records/${record.recordId}`} className={styles.timelineItem} style={{ textDecoration: 'none' }}>
              <div className={styles.timelineHeader}>
                <span className={styles.timelineDate}>
                  <FileText size={13} style={{ display: 'inline', marginRight: 6 }} />
                  {fmtDate(record.visitDate)}
                </span>
                <span className={styles.timelineDoctor}>Dr. {record.doctorName}</span>
              </div>

              <div className={styles.timelineBody}>
                <div className={styles.clinicalInfo}>
                  <div className={styles.infoBlock}>
                    <span className={styles.infoTitle}>Diagnosis</span>
                    <span className={styles.infoContent}>{record.diagnosis}</span>
                  </div>
                  <div className={styles.infoBlock}>
                    <span className={styles.infoTitle}>Treatment</span>
                    <span className={styles.infoContent}>{record.treatment}</span>
                  </div>
                </div>

                <div className={styles.infoBlock}>
                  <span className={styles.infoTitle}>Notes</span>
                  <span className={styles.infoContent}>{record.notes}</span>
                </div>

                <div className={styles.vitalsRow}>
                  {vitals.map((v) => {
                    const val = v.value(record);
                    return (
                      <div key={v.label} className={styles.vitalItem}>
                        <span className={styles.vitalLabel}>{v.label}</span>
                        <span className={`${styles.vitalValue} ${!val ? styles.vitalEmpty : ''}`}>
                          {val || '—'}
                        </span>
                      </div>
                    );
                  })}
                </div>
              </div>
            </Link>
          ))}
        </div>
      )}
    </div>
  );
}
