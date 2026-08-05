import Link from 'next/link';
import { notFound } from 'next/navigation';
import { ArrowLeft, Building2, MapPin, Stethoscope, UserCheck } from 'lucide-react';
import { getDepartmentById, getDoctorsByDepartment } from '@/lib/api';
import styles from '../departments.module.scss';

interface Props {
  params: Promise<{ id: string }>;
}

export default async function DepartmentDetailPage({ params }: Props) {
  const { id } = await params;
  const departmentId = Number(id);

  if (isNaN(departmentId)) notFound();

  const [deptRes, doctorsRes] = await Promise.allSettled([
    getDepartmentById(departmentId),
    getDoctorsByDepartment(departmentId),
  ]);

  if (deptRes.status === 'rejected') notFound();

  const dept = deptRes.value;
  const doctors = doctorsRes.status === 'fulfilled' ? doctorsRes.value : [];

  const fmtDate = (d: string) => new Date(d).toLocaleDateString('en-GB', { day: '2-digit', month: 'short', year: 'numeric' });
  const fmtTime = (t: string) => {
    if (!t) return '—';
    const parts = t.split(':');
    return `${parts[0]}:${parts[1]}`;
  };

  return (
    <div>
      <Link href="/departments" className={styles.backLink}>
        <ArrowLeft size={15} /> Back to Departments
      </Link>

      <div className={styles.pageHeader}>
        <div>
          <h1>{dept.name}</h1>
          <p>
            <MapPin size={12} style={{ display: 'inline', marginRight: 4 }} />
            {dept.location}
          </p>
        </div>
        <span className={`${styles.badge} ${dept.isActive ? styles.active : styles.inactive}`}>
          {dept.isActive ? 'Active' : 'Inactive'}
        </span>
      </div>

      <div className={styles.profileGrid}>
        {/* Left column — department info */}
        <div>
          <div className={styles.card} style={{ marginBottom: '1.5rem' }}>
            <div className={styles.cardHeader}>Department Details</div>
            <div className={styles.cardBody}>
              {[
                ['Name',          dept.name],
                ['Location',      dept.location],
                ['Description',   dept.description],
                ['Head Doctor',   dept.headDoctorName || 'Not assigned'],
                ['Doctor Count',  `${dept.doctorCount} ${dept.doctorCount === 1 ? 'doctor' : 'doctors'}`],
                ['Created Date',  fmtDate(dept.createdDate)],
                ['Status',        dept.isActive ? 'Active' : 'Inactive'],
              ].map(([label, value]) => (
                <div key={label} className={styles.infoRow}>
                  <span className={styles.infoLabel}>{label}</span>
                  <span className={styles.infoValue}>{value}</span>
                </div>
              ))}
            </div>
          </div>
        </div>

        {/* Right column — assigned doctors */}
        <div className={styles.card}>
          <div className={styles.cardHeader}>
            <Stethoscope size={14} style={{ display: 'inline', marginRight: 6 }} />
            Assigned Doctors ({doctors.length})
          </div>
          {doctors.length === 0 ? (
            <div className={styles.empty}>No doctors assigned to this department.</div>
          ) : (
            <table className={styles.table}>
              <thead>
                <tr>
                  <th>Name</th>
                  <th>Specialization</th>
                  <th>Hours</th>
                  <th>Available</th>
                </tr>
              </thead>
              <tbody>
                {doctors.map((doc) => (
                  <tr key={doc.doctorId}>
                    <td>
                      <Link href={`/doctors/${doc.doctorId}`} className={styles.nameCell}>
                        {doc.displayName}
                      </Link>
                    </td>
                    <td>{doc.specialization || '—'}</td>
                    <td>{fmtTime(doc.workingHoursStart)}–{fmtTime(doc.workingHoursEnd)}</td>
                    <td>
                      <span className={`${styles.badge} ${doc.isAvailable ? styles.active : styles.inactive}`}>
                        {doc.isAvailable ? 'Yes' : 'No'}
                      </span>
                    </td>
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
