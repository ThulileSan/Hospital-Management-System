import Link from 'next/link';
import { notFound } from 'next/navigation';
import { ArrowLeft, FileText, User, Stethoscope, Calendar, Activity, Ruler, Weight, Thermometer, HeartPulse } from 'lucide-react';
import { getMedicalRecordById, getPatientById, getDoctorById } from '@/lib/api';
import styles from '../medical-records.module.scss';

interface Props {
  params: Promise<{ id: string }>;
}

export default async function MedicalRecordDetailPage({ params }: Props) {
  const { id } = await params;
  const recordId = Number(id);

  if (isNaN(recordId)) notFound();

  const recordRes = await Promise.resolve(
    getMedicalRecordById(recordId).then(
      (r) => r,
      () => null,
    ),
  );

  if (!recordRes) notFound();
  const record = recordRes;

  const fmtDate = (d: string) =>
    new Date(d).toLocaleDateString('en-GB', { day: '2-digit', month: 'short', year: 'numeric' });
  const fmtDateTime = (d: string) =>
    new Date(d).toLocaleString('en-GB', { day: '2-digit', month: 'short', year: 'numeric', hour: '2-digit', minute: '2-digit' });

  const vitals = [
    { label: 'Height',        value: record.height ? `${record.height} cm` : null,     icon: <Ruler size={14} /> },
    { label: 'Weight',        value: record.weight ? `${record.weight} kg` : null,     icon: <Weight size={14} /> },
    { label: 'Temperature',   value: record.temperature ? `${record.temperature}°C` : null, icon: <Thermometer size={14} /> },
    { label: 'Blood Pressure', value: record.bloodPressure || null,                     icon: <Activity size={14} /> },
    { label: 'Heart Rate',    value: record.heartRate ? `${record.heartRate} bpm` : null, icon: <HeartPulse size={14} /> },
  ];

  return (
    <div>
      <Link href="/medical-records" className={styles.backLink}>
        <ArrowLeft size={15} /> Back to Medical Records
      </Link>

      <div className={styles.pageHeader}>
        <div>
          <h1>Medical Record #{record.recordId}</h1>
          <p>Recorded {fmtDate(record.visitDate)} · Created {fmtDateTime(record.createdDate)}</p>
        </div>
      </div>

      {/* Patient & Doctor */}
      <div className={styles.timelineItem} style={{ marginBottom: '1.5rem' }}>
        <div className={styles.timelineHeader}>
          <span className={styles.timelineDate}>
            <FileText size={13} style={{ display: 'inline', marginRight: 6 }} />
            Visit Information
          </span>
        </div>
        <div className={styles.timelineBody}>
          <div className={styles.clinicalInfo}>
            <div className={styles.infoBlock}>
              <span className={styles.infoTitle}>
                <User size={12} style={{ display: 'inline', marginRight: 4 }} />
                Patient
              </span>
              <span className={styles.infoContent}>
                <Link href={`/patients/${record.patientId}`} className={styles.resultName}>
                  {record.patientName}
                </Link>
              </span>
            </div>
            <div className={styles.infoBlock}>
              <span className={styles.infoTitle}>
                <Stethoscope size={12} style={{ display: 'inline', marginRight: 4 }} />
                Doctor
              </span>
              <span className={styles.infoContent}>
                <Link href={`/doctors/${record.doctorId}`} className={styles.resultName}>
                  Dr. {record.doctorName}
                </Link>
              </span>
            </div>
            <div className={styles.infoBlock}>
              <span className={styles.infoTitle}>
                <Calendar size={12} style={{ display: 'inline', marginRight: 4 }} />
                Visit Date
              </span>
              <span className={styles.infoContent}>{fmtDate(record.visitDate)}</span>
            </div>
            {record.appointmentId && (
              <div className={styles.infoBlock}>
                <span className={styles.infoTitle}>Linked Appointment</span>
                <span className={styles.infoContent}>#{record.appointmentId}</span>
              </div>
            )}
          </div>
        </div>
      </div>

      {/* Clinical Information */}
      <div className={styles.timelineItem} style={{ marginBottom: '1.5rem' }}>
        <div className={styles.timelineHeader}>
          <span className={styles.timelineDate}>Clinical Information</span>
        </div>
        <div className={styles.timelineBody}>
          <div className={styles.infoBlock}>
            <span className={styles.infoTitle}>Diagnosis</span>
            <span className={styles.infoContent}>{record.diagnosis}</span>
          </div>
          <div className={styles.infoBlock} style={{ marginTop: '1rem' }}>
            <span className={styles.infoTitle}>Treatment</span>
            <span className={styles.infoContent}>{record.treatment}</span>
          </div>
          <div className={styles.infoBlock} style={{ marginTop: '1rem' }}>
            <span className={styles.infoTitle}>Notes</span>
            <span className={styles.infoContent}>{record.notes}</span>
          </div>
        </div>
      </div>

      {/* Vitals */}
      <div className={styles.timelineItem}>
        <div className={styles.timelineHeader}>
          <span className={styles.timelineDate}>Patient Vitals</span>
        </div>
        <div className={styles.timelineBody}>
          <div className={styles.vitalsRow}>
            {vitals.map((v) => (
              <div key={v.label} className={styles.vitalItem}>
                <span className={styles.vitalLabel}>{v.label}</span>
                <span className={`${styles.vitalValue} ${!v.value ? styles.vitalEmpty : ''}`}>
                  {v.value || '—'}
                </span>
              </div>
            ))}
          </div>
        </div>
      </div>
    </div>
  );
}
